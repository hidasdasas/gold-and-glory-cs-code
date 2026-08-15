using System;

public class AssetPathAttribute : Attribute
{
	public Type AssetType;

	public bool ShowPreview;

	public float PreviewHeight;

	public AssetPathAttribute(Type t, bool preview = false, float height = 120f)
	{
	}
}
