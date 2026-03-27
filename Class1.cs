using System;

public struct Student
{
	public int stdID;

	private string Name;




	public Student(int StdID, string Name)
	{
		this.StdID = StdID;
		this.Name = Name;

    }

	public string GetStudent()
	{
		string str;
		str = stdID.ToString();
		str += " " + Name;

		return str;
    }
}
