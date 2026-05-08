import { QuickBooksCompanyAddr } from "./quickbooks-companyaddr";
import { QuickBooksCustomerCommunicationAddr } from "./quickbooks-customerCommunicationAddr";
import { QuickBooksCustomerCommunicationEmailAddr } from "./quickbooks-customerCommunicationEmailAddr";
import { QuickBooksEmail } from "./quickbooks-email";
import { QuickBooksLegalAddr } from "./quickbooks-legaladdr";
import { QuickBooksMetaData } from "./quickbooks-metadata";
import { QuickBooksNameValue } from "./quickbooks-namevalue";
import { QuickBooksPrimaryPhone } from "./quickbooks-primaryphone";
import { QuickBooksWebAddr } from "./quickbooks-webaddr";

export interface QuickBooksCompanyInfo {
    id: string;
    companyName: string;
    legalName: string;
    companyAddr: QuickBooksCompanyAddr;
    customerCommunicationAddr: QuickBooksCustomerCommunicationAddr;
    legalAddr: QuickBooksLegalAddr;
    customerCommunicationEmailAddr: QuickBooksCustomerCommunicationEmailAddr;
    primaryPhone: QuickBooksPrimaryPhone;
    companyStartDate: string;
    fiscalYearStartMonth: string;
    country: string;
    email: QuickBooksEmail;
    webAddr: QuickBooksWebAddr;
    supportedLanguages: string;
    nameValue: QuickBooksNameValue[];
    domain: string;
    sparse: boolean;
    syncToken: string;
    metaData: QuickBooksMetaData;
}







