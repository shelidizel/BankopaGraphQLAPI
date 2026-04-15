using GraphQL;
using GraphQL.Client.Http;
using GraphQL.Client.Serializer.Newtonsoft;
using System.Threading.Tasks;

namespace Bankopa.GraphQLService
{
    public class GraphQlService
    {

        private readonly GraphQLHttpClient _client;

        public GraphQlService()
        {
            _client = new GraphQLHttpClient("http://localhost:5090/graphql", new NewtonsoftJsonSerializer());
        }

        //alljournals
        public async Task<List<Journal>> getJournals()
        {
            var request = new GraphQLRequest
            {
                Query = @"
                query() {
                   journals {
                     id,
                     poNumber,
    poDate,
    transType {
      transTypeID,
      transTypeName,
      description,
      drCrID,
    },
    account {
      accountID,
      accountName,
      description
    },
    supplier {
      id,
      name,
      code
    },
    baseCurrency {
      id,
      name,
      description,
      exchangeRate
    },
    poCurrency {
      id,
      name,
      description,
      exchangeRate
    },
    height,
    discountPercent,
    quotationNo,
    quotationDate,
    paymentTerms,
    remarks,
    journalPL {
      journalPLID
    },
    poDetails {
      id
    }

                   }
                 }
                ",
                Variables = new
                {
                }
            };
            var response = await _client.SendQueryAsync<JournalResponseWrapper>(request);

            return response.Data.Journals;
        }

        public async Task<Journal?> GetJournalById(int id)
        {
            var request = new GraphQLRequest
            {
                // 1. Define the variable ($id) in the query header
                // 2. Pass that variable into the field argument (id: $id)
                Query = @"
        query GetJournal($id: Int!) {
            journalById(id: $id) {
                id
                poNumber
                poDate
                supplierId
                poCurrencyId
                baseCurrencyId
                exchangeRate
                discountPercent
                transTypeId
                accountId
                account {
                    accountID
                    accountName
                }
                poCurrency {
                    id
                    name
                    exchangeRate
                }
                baseCurrency {
                    id
                    name
                }
                poDetails {
                    id
                    productCode
                    quantity
                    fob
                    prcInBaseCur
                }
                journalPL {
                    journalPLID
                },
                quotationNo,
                quotationDate,
                paymentTerms,
                remarks,
            }
        }",
                // 3. Assign the actual value to the variable
                Variables = new { id = id }
            };

            // Use a wrapper class to match the 'journalById' property in the JSON response
            var response = await _client.SendQueryAsync<SingleJournalResponseWrapper>(request);

            return response.Data?.JournalById;
        }

        // Helper class for mapping the specific field result
        public class SingleJournalResponseWrapper
        {
            public Journal? JournalById { get; set; }
        }

        public class JournalResponseWrapper
        {
            public List<Journal> Journals { get; set; }
        }

        public class ProductResponseWrapper
        {
            public List<Product> Products { get; set; }
        }

        public class AccountResponseWrapper
        {
            public List<Account> Accounts { get; set; }
        }

        public class SupplierResponseWrapper
        {
            public List<Supplier> Suppliers { get; set; }
        }

        public class CurrencyResponseWrapper
        {
            public List<Currency> Currencies { get; set; }
        }

        public class UnitResponseWrapper
        {
            public List<Unit> Units { get; set; }
        }

        public class TransTypeResponseWrapper
        {
            public List<TransType> TransTypes{ get; set; }
        }


        //addjournal
        public async Task<Journal> addJournal(Journal journal)
        {
            var request = new GraphQLRequest
            {
                Query = @"
                mutation($input: JournalInput!) {
                  addJournal(input: $input) {
                    id
                    poNumber
                    poDate
                    accountId
                    supplierId
                    transTypeId
                    poCurrencyId
                    baseCurrencyId
                    exchangeRate
                    height
                    discountPercent
                    poDetails {
                       productCode
                       quantity
                       prcInBaseCur
                       fob
                    }
                    quotationNo
                
                  }
                }",
                Variables = new
                {
                    input = new { 
                        id = journal.Id,
                        poNumber = journal.PoNumber,
                        poDate = "2024-05-20T00:00:00Z",
                        accountId = journal.AccountId,
                        supplierId = journal.SupplierId, 
                        transTypeId = journal.TransTypeId,
                        poCurrencyId = journal.PoCurrencyId,
                        baseCurrencyId = journal.BaseCurrencyId,
                        exchangeRate = journal.ExchangeRate,
                        height = 2,
                        discountPercent = 1.00,
                        quotationNo = journal.QuotationNo,
                        quotationDate = "2024-05-20T00:00:00Z",
                        paymentTerms = "payment terms",
                        remarks = "remarks totale",
                        photoUrl = "/someurl/",
                        poDetails = journal.PoDetails,
                        journalPL = journal.JournalPL
                    }
                }
            };
            var response = await _client.SendMutationAsync<dynamic>(request);

            if (response.Errors?.Any() == true)
            {
                // Handle errors
                Debug.WriteLine("-===");
                Debug.WriteLine(response.Errors[0].Message);
            }

            return response.Data.addJournal.ToObject<Journal>();
        }
        //updatejournal
        public async Task<Journal> updateJournal(Journal journal)
        {
            var request = new GraphQLRequest
            {
                Query = @"
                mutation($input: JournalInput!) {
                  updateJournal(input: $input) {
                    id
                    poNumber
                    poDate
                    accountId
                    supplierId
                    transTypeId
                    poCurrencyId
                    baseCurrencyId
                    exchangeRate
                    height
                    discountPercent
                    poDetails {
                       productCode
                       quantity
                       prcInBaseCur
                       fob
                    }
                    journalPL {
                       journalPLID
                       ilemID
                       rating
                       unitName
                       rate
                       foB
                       prcInBaseCur
                       isDeleted
                       quantity
                       total
                       description
                    }
                    quotationNo
                
                  }
                }",
                Variables = new
                {
                    input = new
                    {
                        id = journal.Id,
                        poNumber = journal.PoNumber,
                        poDate = "2024-05-20T00:00:00Z",
                        accountId = journal.AccountId,
                        supplierId = journal.SupplierId,
                        transTypeId = journal.TransTypeId,
                        poCurrencyId = journal.PoCurrencyId,
                        baseCurrencyId = journal.BaseCurrencyId,
                        exchangeRate = journal.ExchangeRate,
                        height = 2,
                        discountPercent = 1.00,
                        quotationNo = journal.QuotationNo,
                        quotationDate = "2024-05-20T00:00:00Z",
                        paymentTerms = journal.PaymentTerms,
                        remarks = journal.Remarks,
                        photoUrl = "/someurl/",
                        poDetails = journal.PoDetails,
                        journalPL = journal.JournalPL
                    }
                }
            };
            var response = await _client.SendMutationAsync<dynamic>(request);

            if (response.Errors?.Any() == true)
            {
                // Handle errors
                Debug.WriteLine("-===");
                Debug.WriteLine(response.Errors[0].Message);
            }

            return response.Data.updateJournal.ToObject<Journal>();
        }
        //deletejournal
        public async Task<Journal> deleteJournal(Journal journal)
        {
            var request = new GraphQLRequest
            {
                Query = @"
                mutation($input: JournalInput!) {
                  deleteJournal(input: $input) {
                    id
                    poNumber
                    poDate
                    accountId
                    supplierId
                    transTypeId
                    poCurrencyId
                    baseCurrencyId
                    exchangeRate
                    height
                    discountPercent
                    poDetails {
                       productCode
                       quantity
                       prcInBaseCur
                       fob
                    }
                    journalPL {
                       journalPLID
                       ilemID
                       rating
                       unitName
                       rate
                       foB
                       prcInBaseCur
                       isDeleted
                       quantity
                       total
                       description
                    }
                    quotationNo
                
                  }
                }",
                Variables = new
                {
                    input = new
                    {
                        id = journal.Id,
                        poNumber = journal.PoNumber,
                        poDate = "2024-05-20T00:00:00Z",
                        accountId = journal.AccountId,
                        supplierId = journal.SupplierId,
                        transTypeId = journal.TransTypeId,
                        poCurrencyId = journal.PoCurrencyId,
                        baseCurrencyId = journal.BaseCurrencyId,
                        exchangeRate = journal.ExchangeRate,
                        height = 2,
                        discountPercent = 1.00,
                        quotationNo = journal.QuotationNo,
                        quotationDate = "2024-05-20T00:00:00Z",
                        paymentTerms = journal.PaymentTerms,
                        remarks = journal.Remarks,
                        photoUrl = "/someurl/",
                        poDetails = journal.PoDetails,
                        journalPL = journal.JournalPL
                    }
                }
            };
            var response = await _client.SendMutationAsync<dynamic>(request);

            if (response.Errors?.Any() == true)
            {
                // Handle errors
                Debug.WriteLine("-===");
                Debug.WriteLine(response.Errors[0].Message);
            }

            return response.Data.deleteJournal.ToObject<Journal>();
        }

        public async Task<List<Account>> getAccounts()
        {
            var request = new GraphQLRequest
            {
                Query = @"
                query() {
                   accounts {
                     accountID,
                     accountName,
                     description,
                     accountTypeID,
                     lastUpdated    
                   }
                 }
                ",
                Variables = new
                {
                }
            };
            var response = await _client.SendQueryAsync<AccountResponseWrapper>(request);

            return response.Data.Accounts;
        }

        public async Task<List<Product>> getProducts()
        {
            var request = new GraphQLRequest
            {
                Query = @"
                query() {
                   products {
                     code,
                     name,
                     description,
                     cost,
                     price, 
                   }
                 }
                ",
                Variables = new
                {
                }
            };
            var response = await _client.SendQueryAsync<ProductResponseWrapper>(request);

            return response.Data.Products;
        }

        public async Task<List<Supplier>> getSuppliers()
        {
            var request = new GraphQLRequest
            {
                Query = @"
                query() {
                   suppliers {
                     id,
                     code,
                     inActive,
                     name,
                     email,
                     address,
                     phoneNo,
                     
                   }
                 }
                ",
                Variables = new
                {
                }
            };
            var response = await _client.SendQueryAsync<SupplierResponseWrapper>(request);

            return response.Data.Suppliers;
        }

        public async Task<List<TransType>> getTransTypes()
        {
            var request = new GraphQLRequest
            {
                Query = @"
                query() {
                   transtypes {
                     transTypeID,
                     transTypeName,
                   }
                 }
                ",
                Variables = new
                {
                }
            };
            var response = await _client.SendQueryAsync<TransTypeResponseWrapper>(request);

            return response.Data.TransTypes;
        }
        public async Task<List<Currency>> getCurrencies()
        {
            var request = new GraphQLRequest
            {
                Query = @"
                query() {
                   currencies {
                     id,
                     name,
                     description,
                     exchangeRate
                     
                   }
                 }
                ",
                Variables = new
                {
                }
            };
            var response = await _client.SendQueryAsync<CurrencyResponseWrapper>(request);

            return response.Data.Currencies;
        }

        public async Task<List<Unit>> getUnits()
        {
            var request = new GraphQLRequest
            {
                Query = @"
                query() {
                   units {
                     id,
                     name,
                     description,
                   }
                 }
                ",
                Variables = new
                {
                }
            };
            var response = await _client.SendQueryAsync<UnitResponseWrapper>(request);

            return response.Data.Units;
        }
    }
}
