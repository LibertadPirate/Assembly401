using System;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x02000FA1 RID: 4001
public class VersionNumberClass
{
	// Token: 0x1700124C RID: 4684
	// (get) Token: 0x06007CCA RID: 31946 RVA: 0x001CB4FA File Offset: 0x001C96FA
	public static VersionNumberClass Current
	{
		get
		{
			return VersionNumberClass.Create("0.16.9.0.40087", "", "6", "341");
		}
	}

	// Token: 0x06007CCB RID: 31947 RVA: 0x0046C5BC File Offset: 0x0046A7BC
	public override string ToString()
	{
		return string.Concat(new string[]
		{
			"Major: ",
			this.Major,
			", Minor: ",
			this.Minor,
			", Game: ",
			this.Game,
			", Backend: ",
			this.Backend,
			", Taxonomy: ",
			this.Taxonomy
		});
	}

	// Token: 0x06007CCC RID: 31948 RVA: 0x0046C62C File Offset: 0x0046A82C
	public static VersionNumberClass Create(string major = "0.16.9.0.40087", string minor = "", string backend = "6", string taxonomy = "341")
	{
		VersionNumberClass versionNumberClass = new VersionNumberClass
		{
			Major = major,
			Minor = minor,
			Game = minor,
			Backend = backend,
			Taxonomy = taxonomy
		};
		string str = "Version: ";
		VersionNumberClass versionNumberClass2 = versionNumberClass;
		Debug.Log(str + ((versionNumberClass2 != null) ? versionNumberClass2.ToString() : null));
		return versionNumberClass;
	}

	// Token: 0x04006A4F RID: 27215
	[JsonProperty("major")]
	public string Major;

	// Token: 0x04006A50 RID: 27216
	[JsonProperty("minor")]
	public string Minor;

	// Token: 0x04006A51 RID: 27217
	[JsonProperty("game")]
	public string Game;

	// Token: 0x04006A52 RID: 27218
	[JsonProperty("backend")]
	public string Backend;

	// Token: 0x04006A53 RID: 27219
	[JsonProperty("taxonomy")]
	public string Taxonomy;
}
