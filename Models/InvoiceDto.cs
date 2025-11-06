using Google.Cloud.Firestore;

[FirestoreData]
public class InvoiceDto
{
    [FirestoreProperty]
    public string InvoiceNumber { get; set; } = string.Empty;

    [FirestoreProperty]
    public string ClientName { get; set; } = string.Empty;

    [FirestoreProperty]
    public decimal Amount { get; set; }

    [FirestoreProperty]
    public string Status { get; set; } = string.Empty;

    [FirestoreProperty]
    public Timestamp? DueDate { get; set; }   // ruaj si Timestamp

    [FirestoreProperty]
    public string FileUrl { get; set; } = string.Empty;

    [FirestoreProperty]
    public Timestamp? CreatedAt { get; set; }   // shto edhe CreatedAt
}
