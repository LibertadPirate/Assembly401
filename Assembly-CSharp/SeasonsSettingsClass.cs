using System;
using UnityEngine;

// Token: 0x02001564 RID: 5476
public class SeasonsSettingsClass
{
	// Token: 0x17001A76 RID: 6774
	// (get) Token: 0x0600AD96 RID: 44438 RVA: 0x001EB599 File Offset: 0x001E9799
	public static SeasonsSettingsClass Default
	{
		get
		{
			return new SeasonsSettingsClass
			{
				SpringSnowFactor = SeasonsSettingsClass.SpringSnowFactorDefault
			};
		}
	}

	// Token: 0x0600AD97 RID: 44439 RVA: 0x001EB5AB File Offset: 0x001E97AB
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteVector3(this.SpringSnowFactor);
	}

	// Token: 0x0600AD98 RID: 44440 RVA: 0x001EB5B9 File Offset: 0x001E97B9
	public void Deserialize(EFTReaderClass reader)
	{
		this.SpringSnowFactor = reader.ReadVector3();
	}

	// Token: 0x0600AD99 RID: 44441 RVA: 0x001EB5C7 File Offset: 0x001E97C7
	public void Serialize(GInterface131 stream)
	{
		stream.Write(this.SpringSnowFactor);
	}

	// Token: 0x0600AD9A RID: 44442 RVA: 0x001EB5D5 File Offset: 0x001E97D5
	public void Deserialize(IDataReader stream)
	{
		this.SpringSnowFactor = stream.ReadVector3();
	}

	// Token: 0x04008BFF RID: 35839
	public static Vector3 SpringSnowFactorDefault = new Vector3(0.3f, 0.3f, 0.1f);

	// Token: 0x04008C00 RID: 35840
	public Vector3 SpringSnowFactor = SeasonsSettingsClass.SpringSnowFactorDefault;
}
