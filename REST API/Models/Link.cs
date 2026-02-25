namespace PeopleInterestsApi.Models;

public class Link
{
    public int LinkId {get; set;}
    public string URL {get; set;} = null! ;

    public int PersonInterestId {get; set;}
    public PersonInterest PersonInterest {get; set;} = null! ;
}
