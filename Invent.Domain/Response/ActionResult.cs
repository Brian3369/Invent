namespace Invent.Domain.Response
{
    public class ActionResult
    {
        public ActionResult()
        {
            IsSuccess = true;
        }

        public bool IsSuccess { get; set; }
        public string? Message { get; set; }
        public dynamic? Data { get; set; }
    }
}
