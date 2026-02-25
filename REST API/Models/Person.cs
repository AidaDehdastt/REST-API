namespace PeopleInterestsApi.Models;

public class Person
{
    public int PersonId {get; set;} 
    public string FirstName {get; set;} = null! ;
    public string LastName {get; set;} = null! ;
    public string PhoneNumber {get; set;} = null! ; 

    public ICollection<PersonInterest> Personinterests {get; set;} = new List <PersonInterest> ();
}
