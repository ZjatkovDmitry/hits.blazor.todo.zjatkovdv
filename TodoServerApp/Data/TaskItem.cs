using System.ComponentModel.DataAnnotations;

namespace TodoServerApp.Data;

public class TaskItem
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите заголовок.")]
    public string? Title { get; set; }

    [Required(ErrorMessage = "Введите описание.")]
    public string? Description { get; set; }

    public DateTime? CreatedDate { get; set; }
    public DateTime? FinishDate { get; set; }
}
