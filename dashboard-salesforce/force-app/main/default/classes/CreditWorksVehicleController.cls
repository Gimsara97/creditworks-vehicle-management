
public with sharing class CreditWorksVehicleController {

    @AuraEnabled(cacheable=true)
    public static List<Vehiclee__c> getVehicles() {

        return [
            SELECT
                Id,
                Name,
                External_Vehicle_ID__c,
                Owner_Name__c,
                Manufacturer__c,
                Manufacture_Year__c,
                Weight__c,
                Category__c,
                LastModifiedDate
            FROM Vehiclee__c
            WITH USER_MODE
            ORDER BY LastModifiedDate DESC
            LIMIT 200
        ];
    }
}
