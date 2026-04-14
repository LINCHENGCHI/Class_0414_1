using System;

public class Person
{
    // 父類別功能可以被修改。如果子類別沒覆寫，就用父類別的；覆寫了，就用子類別的。 
    public virtual string GetName()
	{
		return "Person";
	}
}

public class Student : Person 
{
    public override string GetName()
    {
        return "Student";
    }
}
public class Teacher : Person
{
    public new string GetName()
    {
        return "Teacher";
    }
}

