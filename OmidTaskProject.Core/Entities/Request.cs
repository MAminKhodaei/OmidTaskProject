using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OmidTaskProject.Core.Entities;
#region Enums


/// <summary>
/// وضعیت یک درخواست (Request)
/// </summary>
public enum RequestStatus
{
    Pending = 0, // در انتظار
    InProgress = 1, // در حال انجام
    Completed = 2, // انجام شده
    Cancelled = 3, // لغو شده
    Rejected = 4 // رد شده
}


#endregion
public class Request
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid MerchantId { get; set; }
    public Merchant Merchant { get; set; } = null!;

    [Required]
    public Guid RequestTypeId { get; set; }
    public RequestType RequestType { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


    public DateTime? ScheduledFor { get; set; }


    [Required]
    public string Content { get; set; } = null!;

    public RequestStatus Status { get; set; } = RequestStatus.Pending;

    public string? Description { get; set; }


    /// <summary>
    /// Metadata: ذخیره به صورت Dictionary&lt;string, MetadataValue&gt;
    /// * در دیتابیس با converter به JSON تبدیل شود.
    /// * توجه: طبق درخواست شما، ارزش‌ها می‌توانند string یا boolean باشند.
    /// </summary>
    [NotMapped]
    public Dictionary<string, MetadataValue> Metadata { get; set; } = new();


    /// <summary>
    /// این فیلد برای نگهداری JSON متادیتا در جدول ایجاد می شود.
    /// مقدار آن توسط EF Core ValueConverter (در Infrastructure) نگهداری و تبدیل می‌شود.
    /// </summary>
    [Column("MetadataJson", TypeName = "nvarchar(max)")]
    public string MetadataJson { get; set; } = "{}";


    public ICollection<RequestEvent> Events { get; set; } = new HashSet<RequestEvent>();
}
