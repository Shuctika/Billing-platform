using MongoDB.Bson;
using SalesApis.enums;

namespace SalesApis.Services.Helpers;

public static class PaymentAllocationHelper
{
    public static void ValidateAllocations(
        List<AllocationLine> allocations,
        decimal receivedAmount)
    {
        ArgumentNullException.ThrowIfNull(allocations);

        if (receivedAmount <= 0 ||
            receivedAmount != RoundMoney(receivedAmount))
        {
            throw new ArgumentException(
                "Invalid received amount.");
        }

        if (allocations.Count > 500)
        {
            throw new ArgumentException(
                "Too many allocation lines.");
        }

        decimal total = 0;

        foreach (var allocation in allocations)
        {
            if (allocation is null)
            {
                throw new ArgumentException(
                    "Invalid allocation line.");
            }

            NormalizeId(allocation.InvoiceId);

            if (allocation.ItemId is not null)
            {
                NormalizeId(allocation.ItemId);
            }

            if (allocation.Amount <= 0 ||
                allocation.Amount != RoundMoney(allocation.Amount))
            {
                throw new ArgumentException(
                    "Allocation must be positive and contain " +
                    "at most two decimal places.");
            }

            total += allocation.Amount;

            if (total > receivedAmount)
            {
                throw new ArgumentException(
                    "Total allocations exceed received amount.");
            }
        }
    }

    public static void ValidateInvoice(
        Invoice invoice,
        string companyId,
        string customerId,
        string currency)
    {
        if (NormalizeId(invoice.CompanyId) !=
            NormalizeId(companyId))
        {
            throw new InvalidOperationException(
                "Invoice belongs to another company.");
        }

        if (NormalizeId(invoice.CustomerId) !=
            NormalizeId(customerId))
        {
            throw new InvalidOperationException(
                "Invoice belongs to another customer.");
        }

        if (invoice.Currency != currency)
        {
            throw new InvalidOperationException(
                "Invoice currency does not match.");
        }

        if (invoice.InvoiceStatus != InvoiceStatus.Issued)
        {
            throw new InvalidOperationException(
                "Only issued invoices can receive payments.");
        }

        if (invoice.Items.Any(x =>
            x.TotalAmount < 0 ||
            x.PaidAmount < 0 ||
            x.PaidAmount > x.TotalAmount ||
            x.PaidAmount != RoundMoney(x.PaidAmount) ||
            x.TotalAmount != RoundMoney(x.TotalAmount)))
        {
            throw new InvalidOperationException(
                "Invoice contains invalid item balances.");
        }

        if (invoice.Items.Sum(x => x.PaidAmount)
            != invoice.PaidAmount)
        {
            throw new InvalidOperationException(
                "Invoice payment balance is inconsistent.");
        }

        if (invoice.Items.Sum(x => x.TotalAmount)
            != invoice.TotalAmount)
        {
            throw new InvalidOperationException(
                "Invoice total is inconsistent.");
        }
    }

    public static List<AllocationLine> ApplyAllocations(
        List<AllocationLine> allocations,
        Dictionary<string, Invoice> invoiceMap)
    {
        var itemMaps = BuildItemMaps(invoiceMap);

        var resolvedAllocations =
            new List<AllocationLine>();

        foreach (var allocation in allocations)
        {
            string invoiceId =
                NormalizeId(allocation.InvoiceId);

            if (!invoiceMap.TryGetValue(
                invoiceId, out var invoice))
            {
                throw new KeyNotFoundException(
                    "Invoice not found.");
            }

            if (allocation.ItemId is not null)
            {
                AllocateToItem(
                    invoice,
                    itemMaps[invoiceId],
                    NormalizeId(allocation.ItemId),
                    allocation.Amount,
                    resolvedAllocations);
            }
            else
            {
                AllocateToInvoice(
                    invoice,
                    allocation.Amount,
                    resolvedAllocations);
            }
        }

        return resolvedAllocations;
    }

    private static void AllocateToItem(
        Invoice invoice,
        Dictionary<string, InvoiceItem> itemMap,
        string itemId,
        decimal amount,
        List<AllocationLine> resolvedAllocations)
    {
        if (!itemMap.TryGetValue(itemId, out var item))
        {
            throw new KeyNotFoundException(
                $"Item not found in invoice " +
                $"{invoice.InvoiceNumber}.");
        }

        ApplyToItem(
            invoice,
            item,
            amount,
            resolvedAllocations);
    }

    private static void AllocateToInvoice(
        Invoice invoice,
        decimal amount,
        List<AllocationLine> resolvedAllocations)
    {
        decimal remaining = amount;

        foreach (var item in invoice.Items)
        {
            if (remaining == 0)
                break;

            if (item.DueAmount <= 0)
                continue;

            decimal allocation = Math.Min(
                remaining,
                item.DueAmount);

            ApplyToItem(
                invoice,
                item,
                allocation,
                resolvedAllocations);

            remaining -= allocation;
        }

        if (remaining != 0)
        {
            throw new InvalidOperationException(
                $"Allocation exceeds outstanding amount " +
                $"of invoice {invoice.InvoiceNumber}.");
        }
    }

    private static void ApplyToItem(
        Invoice invoice,
        InvoiceItem item,
        decimal amount,
        List<AllocationLine> resolvedAllocations)
    {
        if (amount <= 0 ||
            amount != RoundMoney(amount) ||
            amount > item.DueAmount)
        {
            throw new InvalidOperationException(
                $"Invalid allocation for item {item.ItemName}.");
        }

        item.PaidAmount += amount;

        resolvedAllocations.Add(new AllocationLine
        {
            InvoiceId = invoice.Id,
            ItemId = item.Id,
            Amount = amount
        });
    }

    public static void ReverseAllocations(
        List<AllocationLine> allocations,
        Dictionary<string, Invoice> invoiceMap)
    {
        var itemMaps = BuildItemMaps(invoiceMap);

        foreach (var allocation in allocations)
        {
            string invoiceId =
                NormalizeId(allocation.InvoiceId);

            if (!itemMaps.TryGetValue(
                invoiceId, out var itemMap))
            {
                throw new KeyNotFoundException(
                    "Previously allocated invoice not found.");
            }

            if (allocation.ItemId is null)
            {
                throw new InvalidOperationException(
                    "Stored allocation must contain an item ID.");
            }

            string itemId =
                NormalizeId(allocation.ItemId);

            if (!itemMap.TryGetValue(
                itemId, out var item))
            {
                throw new KeyNotFoundException(
                    "Previously allocated item not found.");
            }

            if (allocation.Amount <= 0 ||
                allocation.Amount != RoundMoney(allocation.Amount) ||
                allocation.Amount > item.PaidAmount)
            {
                throw new InvalidOperationException(
                    "Cannot reverse previous allocation.");
            }

            item.PaidAmount -= allocation.Amount;
        }
    }

    private static Dictionary<string,
        Dictionary<string, InvoiceItem>> BuildItemMaps(
            Dictionary<string, Invoice> invoiceMap)
    {
        return invoiceMap.ToDictionary(
            x => x.Key,
            x => x.Value.Items.ToDictionary(
                item => NormalizeId(item.Id)));
    }

    public static decimal RoundMoney(decimal amount)
    {
        return Math.Round(
            amount,
            2,
            MidpointRounding.AwayFromZero);
    }

    public static string NormalizeId(string id)
    {
        if (!ObjectId.TryParse(id, out var objectId))
        {
            throw new ArgumentException(
                "Invalid ObjectId.");
        }

        return objectId.ToString();
    }
}