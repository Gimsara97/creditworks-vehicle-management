
import { LightningElement, wire } from 'lwc';

import getVehicles from
    '@salesforce/apex/CreditWorksVehicleController.getVehicles';

import { refreshApex } from '@salesforce/apex';

import {
    subscribe,
    unsubscribe,
    onError,
    isEmpEnabled
} from 'lightning/empApi';

const CHANNEL = '/data/Vehiclee__ChangeEvent';

const COLUMNS = [
    {
        label: 'Vehicle',
        fieldName: 'Name'
    },
    {
        label: 'External ID',
        fieldName: 'External_Vehicle_ID__c'
    },
    {
        label: 'Owner',
        fieldName: 'Owner_Name__c'
    },
    {
        label: 'Manufacturer',
        fieldName: 'Manufacturer__c'
    },
    {
        label: 'Year',
        fieldName: 'Manufacture_Year__c',
        type: 'number',
        typeAttributes: {
            minimumFractionDigits: 0,
            maximumFractionDigits: 0
        }
    },
    {
        label: 'Weight (kg)',
        fieldName: 'Weight__c',
        type: 'number'
    },
    {
        label: 'Category',
        fieldName: 'Category__c'
    }
];

export default class CreditWorksVehicleDashboard extends LightningElement {

    columns = COLUMNS;
    vehicles = [];
    isLoading = true;
    errorMessage = '';
    statusMessage = 'Loading vehicle records...';

    wiredVehiclesResult;
    subscription;
    isDisconnected = false;

    // 1. Retrieve vehicle records from Apex
    @wire(getVehicles)
    wiredVehicles(result) {
        this.wiredVehiclesResult = result;

        if (result.data) {
            this.vehicles = result.data;
            this.isLoading = false;
            this.errorMessage = '';

            this.statusMessage = `${this.vehicles.length} vehicle(s) loaded`;
        } else if (result.error) {
            this.isLoading = false;
            this.errorMessage = 'Unable to load vehicle records.';
            console.error('Apex query failed:', result.error);
        }
    }

    // 2. Subscribe when the component opens
    connectedCallback() {
        this.isDisconnected = false;
        void this.startSubscription();
    }

    async startSubscription() {
        try {
            const enabled = await isEmpEnabled();

            if (!enabled) {
                this.statusMessage =
                    'Live events unavailable. Use Refresh Vehicles.';
                return;
            }

            onError((error) => {
                console.error('Streaming error:', error);
                this.errorMessage =
                    'Live event connection error. Try reopening the dashboard.';
            });

            const subscription = await subscribe(
                CHANNEL,
                -1,
                (message) => {
                    console.log(
                        'Vehicle change received:',
                        message.data.payload.ChangeEventHeader
                            .changeType
                    );

                    void this.refreshVehicles();
                }
            );

            if (this.isDisconnected) {
                await unsubscribe(subscription, () => {});
                return;
            }

            this.subscription = subscription;
            this.statusMessage = 'Live updates connected';
        } catch (error) {
            console.error('Subscription failed:', error);
            this.errorMessage =
                'Unable to subscribe to live vehicle updates.';
        }
    }

    // 3. Refresh Apex data without reloading the page
    async refreshVehicles() {
        if (!this.wiredVehiclesResult) {
            return;
        }

        try {
            await refreshApex(this.wiredVehiclesResult);
            this.errorMessage = '';
        } catch (error) {
            console.error('Refresh failed:', error);
            this.errorMessage =
                'Unable to refresh vehicle data.';
        }
    }

    async handleRefresh() {
        await this.refreshVehicles();
    }

    // 4. Disconnect when the component closes
    disconnectedCallback() {
        this.isDisconnected = true;

        if (this.subscription) {
            const activeSubscription = this.subscription;
            this.subscription = null;

            void unsubscribe(
                activeSubscription,
                () => {}
            ).catch((error) => {
                console.error('Unsubscribe failed:', error);
            });
        }
    }
}
