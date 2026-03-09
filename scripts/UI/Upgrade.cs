using System;

public class Upgrade
{
	public string Title;
	public string Description;
	public Action Apply;

	public Upgrade(string title, string description, Action apply)
	{
		Title = title;
		Description = description;
		Apply = apply;
	}
}
