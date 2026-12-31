using MyMvcApp2.Enums;

namespace MyMvcApp2.Models
{
    public class ToastViewModel
    {
        public AlertType Status { get; set; } = AlertType.Info;

        public string Message { get; set; } = string.Empty;

        public string AlertClass => Status switch
        {
            AlertType.Success => "alert-success",
            AlertType.Info => "alert-info",
            AlertType.Warning => "alert-warning",
            AlertType.Error => "alert-error",
            _ => "alert-info"
        };

        public string AlertContentClass => Status switch
        {
            AlertType.Success => "text-success-content",
            AlertType.Info => "text-info-content",
            AlertType.Warning => "text-warning-content",
            AlertType.Error => "text-error-content",
            _ => "text-info-content"
        };
    }
}
