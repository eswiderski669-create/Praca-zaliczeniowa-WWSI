using System;

// ==========================================================
// 1. LOGIKA WYWOŁANIA (Instrukcje najwyższego poziomu)
// ==========================================================

// Refaktoryzacja: Usuwamy InvoiceService i korzystamy bezpośrednio z Repository
var repository = new RefactoringToDesignPatterns.CH01_CodeSmells.Solutions_ES.InvoiceRepository();

// Naprawiono literówkę: 'repostitory' -> 'repository'
var invoice = repository.GetInvoiceById(123);

repository.SaveInvoice(invoice);

Console.WriteLine($"Przetworzono fakturę o ID: {invoice.Id}");


// ==========================================================
// 2. DEKLARACJA PRZESTRZENI NAZW I TYPÓW
// ==========================================================

namespace RefactoringToDesignPatterns.CH01_CodeSmells.Solutions_ES
{
    // Klasa modelu
    public class Invoice
    {
        public int Id { get; set; }
    }

    // Klasa bazowa (Repository), która wykonuje faktyczną pracę
    public class InvoiceRepository
    {
        public Invoice GetInvoiceById(int id)
        {
            return new Invoice { Id = id };
        }

        public void SaveInvoice(Invoice invoice)
        {
            Console.WriteLine($"Faktura {invoice.Id} została zapisana w bazie danych.");
        }
    }

    /* KLASA INVOICE SERVICE ZOSTAŁA USUNIĘTA 
       Była klasycznym przykładem "Middle Man" - nie wnosiła żadnej logiki, 
       a jedynie przekazywała wywołania dalej.
    */
}