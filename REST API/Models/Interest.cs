namespace PeopleInterestsApi.Models;

public class Interest
{
    public int InterestId {get; set;}
    public string Title {get; set;} = null!;
    public string Description {get; set;} = null!;
    
    public ICollection<PersonInterest> PersonInterests {get; set;} = new List <PersonInterest> ();
}
