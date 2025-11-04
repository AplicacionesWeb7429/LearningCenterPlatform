namespace learningcenterplatform.Publishing.Domain.Model.Aggregate;

public partial class Tutorial
{
    public int Id { get; }
    
    public string Title { get; private set; }
    
    public string Summary { get; private set; }
    
    public int CategoryId { get; private set; }
    
    
}