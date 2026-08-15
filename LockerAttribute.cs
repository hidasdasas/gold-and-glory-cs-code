using System;

public class LockerAttribute : Attribute
{
	public bool isLock;

	public LockerAttribute(bool value = false)
	{
	}
}
