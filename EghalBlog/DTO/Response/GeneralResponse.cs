namespace EghalBlog.DTO.Response
{
    public class GeneralResponse
    {
        public bool IsSuccess { get; set; }
        public dynamic Data { get; set; }

        public GeneralResponse(bool isSuccess, object data)
        {
            IsSuccess = isSuccess;
            Data = data;
        }

    }
}
