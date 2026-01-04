namespace SampleFE
{
    public class ApiResponse<T>
    {
        public T? Value { get; set; } //Mac dinh thuoc tinh value de lay data tu json
        public bool Succeeded { get; set; } //Mac dinh thuoc tinh de lay result tu Identity(true/false)
    }
}
