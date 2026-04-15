using BankopaGraphQL.Data;
using BankopaGraphQL.models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System.Diagnostics;
using System.Text.Json;

namespace BankopaGraphQL.GraphQL
{
    public class Mutation
    {
        public async Task<Brand> AddBrand(string name, int subCategoryId, [Service] BankopaGraphQLDBContext context)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Brand name cannot be empty");

            if (!await context.Subcategories.AnyAsync(a => a.Id == subCategoryId))
                throw new InvalidOperationException($"Subcategory with ID {subCategoryId} not found ");

            var brand = new Brand { Name = name.Trim(), SubcategoryId = subCategoryId };
            context.Brands.Add(brand);
            await context.SaveChangesAsync();

            return await context.Brands
                .Include(b => b.Subcategory)
                .FirstAsync(b => b.Id == brand.Id);

        }

        public async Task<Brand> UpdateBrand( int id, string name, [Service] BankopaGraphQLDBContext context)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Brand name cannot be empty");

            var brand = await context.Brands.FindAsync(id);

            if (brand == null)
                throw new InvalidOperationException($"Brand with id {id} not found");

            brand.Name = name;
            await context.SaveChangesAsync();

            return await context.Brands
                .Include(b => b.Subcategory)
                .FirstAsync(b => b.Id == brand.Id);
        }

        public async Task<bool> DeleteBrand(int id, [Service] BankopaGraphQLDBContext context) {

            var brand = await context.Brands.FindAsync(id);
            if (brand == null) return false;
            context.Brands.Remove(brand);
            await context.SaveChangesAsync();
            return true;

        }

       public async Task<Journal?> AddJournal(
        Journal input, 
        [Service] BankopaGraphQLDBContext context)
    {
            string jsonContent = JsonSerializer.Serialize(input);
            Debug.WriteLine("++++");
            Debug.WriteLine(jsonContent);
        // 1. Validation Logic
        if (string.IsNullOrWhiteSpace(input.PoNumber))
            throw new GraphQLException("PO Number cannot be empty");

        if (string.IsNullOrWhiteSpace(input.QuotationNo))
            throw new GraphQLException("Quotation Number cannot be empty");


            if (input.PoDate == default)

                throw new ArgumentException("PO Date has to be a valid date");


            if (input.QuotationDate == default)

                throw new ArgumentException("Quotation Date has to be a valid date");


            if (!await context.TransTypes.AnyAsync(a => a.TransTypeID == input.TransTypeId))

                throw new InvalidOperationException($"Trans Type with ID {input.TransTypeId} not found ");


            if (!await context.Accounts.AnyAsync(a => a.AccountID == input.AccountId))

                throw new InvalidOperationException($"Account with ID {input.AccountId} not found ");


            if (!await context.Suppliers.AnyAsync(a => a.Id == input.SupplierId))

                throw new InvalidOperationException($"Supplier with ID {input.SupplierId} not found ");


            if (!await context.Currencies.AnyAsync(a => a.Id == input.BaseCurrencyId))

                throw new InvalidOperationException($"Base Currency with ID {input.BaseCurrencyId} not found ");


            if (!await context.Currencies.AnyAsync(a => a.Id == input.PoCurrencyId))

                throw new InvalidOperationException($"Currency with ID {input.PoCurrencyId} not found ");

            try {
                // 2. Mapping Input to Entity
                var journal = new Journal
                {
                    PoNumber = input.PoNumber,
                    PoDate = input.PoDate,
                    TransTypeId = input.TransTypeId,
                    AccountId = input.AccountId,
                    SupplierId = input.SupplierId,
                    BaseCurrencyId = input.BaseCurrencyId,
                    PoCurrencyId = input.PoCurrencyId,
                    ExchangeRate = input.ExchangeRate,
             
                    DiscountPercent = input.DiscountPercent,
                    QuotationNo = input.QuotationNo,
                    QuotationDate = input.QuotationDate,
                    //PaymentTerms = input.PaymentTerms,
                    //Remarks = input.Remarks,
                    //PhotoUrl = input.PhotoUrl,

                    // Map the Lists
                    PoDetails = (input.PoDetails ?? Enumerable.Empty<PoDetail>()).Select(d => new PoDetail
                    {
                        ProductCode = d.ProductCode,
                        Quantity = d.Quantity,
                        Fob = d.Fob,
                        PrcInBaseCur = d.PrcInBaseCur
                    }).ToList(),

                    // If JournalPL is null, it maps an empty list instead of crashing
                    JournalPL = (input.JournalPL ?? Enumerable.Empty<JournalPL>()).Select(p => new JournalPL
                    {
                        IlemID = p.IlemID,
                        Rating = p.Rating,
                        UnitName = p.UnitName,
                        Rate = p.Rate,
                        FoB = p.FoB,
                        PrcInBaseCur = p.PrcInBaseCur,
                        Quantity = p.Quantity,
                        Total = p.Total,
                        Description = p.Description
                    }).ToList()
                };

                // 3. Persist
                context.Journals.Add(journal);
                await context.SaveChangesAsync();

                return journal;
            } catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
            
        }

        public async Task<Journal?> UpdateJournal(
        Journal input,
        [Service] BankopaGraphQLDBContext context)
        {
            Debug.WriteLine("++++====");
            Debug.WriteLine(input.TransTypeId);
            // 1. Validation Logic
            if (string.IsNullOrWhiteSpace(input.PoNumber))
                throw new GraphQLException("PO Number cannot be empty");

            if (string.IsNullOrWhiteSpace(input.QuotationNo))
                throw new GraphQLException("Quotation Number cannot be empty");


            if (input.PoDate == default)

                throw new ArgumentException("PO Date has to be a valid date");


            if (input.QuotationDate == default)

                throw new ArgumentException("Quotation Date has to be a valid date");


            if (!await context.TransTypes.AnyAsync(a => a.TransTypeID == input.TransTypeId))

                throw new InvalidOperationException($"Trans Type with ID {input.TransTypeId} not found ");


            if (!await context.Accounts.AnyAsync(a => a.AccountID == input.AccountId))

                throw new InvalidOperationException($"Account with ID {input.AccountId} not found ");


            if (!await context.Suppliers.AnyAsync(a => a.Id == input.SupplierId))

                throw new InvalidOperationException($"Supplier with ID {input.SupplierId} not found ");


            if (!await context.Currencies.AnyAsync(a => a.Id == input.BaseCurrencyId))

                throw new InvalidOperationException($"Base Currency with ID {input.BaseCurrencyId} not found ");


            if (!await context.Currencies.AnyAsync(a => a.Id == input.PoCurrencyId))

                throw new InvalidOperationException($"Currency with ID {input.PoCurrencyId} not found ");

            if (!await context.Journals.AnyAsync(a => a.Id == input.Id))

                throw new InvalidOperationException($"Journal with ID {input.Id} not found ");


            try
            {
                var journal_found = await context.Journals
       .Include(j => j.JournalPL)
       .Include(j => j.PoDetails)
       .FirstOrDefaultAsync(j => j.Id == input.Id);

                journal_found.JournalPL.Clear();
                journal_found.PoDetails.Clear();


                // 2. Mapping Input to Entity
                //var journal = new Journal
                //{
                journal_found.PoNumber = input.PoNumber;
                journal_found.PoDate = input.PoDate;
                journal_found.TransTypeId = input.TransTypeId;
                journal_found.AccountId = input.AccountId;
                journal_found.SupplierId = input.SupplierId;
                journal_found.BaseCurrencyId = input.BaseCurrencyId;
                journal_found.PoCurrencyId = input.PoCurrencyId;
                journal_found.ExchangeRate = input.ExchangeRate;
                journal_found.Height = input.Height;
                journal_found.DiscountPercent = input.DiscountPercent;
                journal_found.QuotationNo = input.QuotationNo;
                journal_found.QuotationDate = input.QuotationDate;
                journal_found.PaymentTerms = input.PaymentTerms;
                journal_found.Remarks = input.Remarks;
                journal_found.PhotoUrl = input.PhotoUrl;

                // Map the Lists
                journal_found.PoDetails = input.PoDetails.Select(d => new PoDetail
                {
                    ProductCode = d.ProductCode,
                    Quantity = d.Quantity,
                    Fob = d.Fob,
                    PrcInBaseCur = d.PrcInBaseCur
                }).ToList();

                journal_found.JournalPL = input.JournalPL.Select(p => new JournalPL
                {
                    IlemID = p.IlemID,
                    Rating = p.Rating,
                    UnitName = p.UnitName,
                    Rate = p.Rate,
                    FoB = p.FoB,
                    PrcInBaseCur = p.PrcInBaseCur,
                    Quantity = p.Quantity,
                    Total = p.Total,
                    Description = p.Description
                }).ToList();
                //};

                //// 3. Persist
                //context.Journals.Add(journal);
                await context.SaveChangesAsync();

                return journal_found;
            }
            catch (Exception ex) {
                Debug.WriteLine("-----");
                Debug.WriteLine(ex.Message);
                return null;
            }

           
        }

        public async Task<Journal> DeleteJournal(
       Journal input,
       [Service] BankopaGraphQLDBContext context)
        {
            

            if (!await context.Journals.AnyAsync(a => a.Id == input.Id))

                throw new InvalidOperationException($"Journal with ID {input.Id} not found ");

            var journal_found = await context.Journals
        .Include(j => j.JournalPL)
        .Include(j => j.PoDetails)
        .FirstOrDefaultAsync(j => j.Id == input.Id);

            context.Journals.Remove(journal_found);

            
            await context.SaveChangesAsync();

            
            return journal_found;
        }



    }
}
