using System.Security;

public class Program
{
    static void Main()
    {
        Permissions myPermissions = (Permissions)12;
        //7 =read , these other numbers all mean something important, the combination of these things together 
        //equals different security permissions for different user groups on 

        Permissions myPermissions = (int)Permissions.Delete | Permissions.Update;
                                                   //uses OR in a special way, to start asking is this true or that true as a binary, is it on?
        myPermissions |= Permissions.Read;
        Console.WriteLine(myPermissions);

        //if my permisions.HasFlag(Permisisions.Read)) // the effect of using the singular or 
        //{
        // Console.WriteLine("I can read!");
        //}

        if(myPermisision.HasFlag(Permissions.Read) && myPermissions.HasFlag(Permissions.Write))//the best way to write these flag permissions
        {
            Console.WriteLine("I can read!");
        }
  
//and now a way to do things badly like a table filled with 20 years of settings and values and a way to do them good

//bad
bool read = true;
bool Write = true;
bool Delete = true;
bool Update = true;
bool RedButton = true;
bool read = true;
bool read = true;

//good but cant figure out the right way to spell it
// permission my permissinos = mypermsisions() 12 


}

//by declaring that these enum values are flags, it gives you fancy flag powers 
//flags most likely does not take away from an enum, but for simplicity you might put non flag enums above. Mr Jensen said not that deep

[Flags]
enum Permissions
    {
        
        None = 0,
        Read = 1,
        Write = 2,
        Delete = 4,
        Update = 8,
        RedButton = 16,
    }

}