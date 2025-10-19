using System;
using System.Threading.Tasks;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using UnityEngine;

// Token: 0x020007CF RID: 1999
[CreateAssetMenu(menuName = "Seasons/SeasonsMaterial")]
[Serializable]
public class SeasonsMaterial : SerializedScriptableObject, GInterface43
{
	// Token: 0x17000A48 RID: 2632
	// (get) Token: 0x06004227 RID: 16935 RVA: 0x001A397E File Offset: 0x001A1B7E
	public static LoggerClass Logger
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x06004228 RID: 16936 RVA: 0x001A3985 File Offset: 0x001A1B85
	public Task LoadSummer()
	{
		this._loadedMaterial = this._summerMaterial;
		return Task.CompletedTask;
	}

	// Token: 0x06004229 RID: 16937 RVA: 0x001A3998 File Offset: 0x001A1B98
	public Task LoadAutumn()
	{
		this._loadedMaterial = this._autumnMaterial;
		return Task.CompletedTask;
	}

	// Token: 0x0600422A RID: 16938 RVA: 0x001A39AB File Offset: 0x001A1BAB
	public Task LoadAutumnLate()
	{
		this._loadedMaterial = this._autumnLateMaterial;
		return Task.CompletedTask;
	}

	// Token: 0x0600422B RID: 16939 RVA: 0x001A39BE File Offset: 0x001A1BBE
	public Task LoadWinter()
	{
		this._loadedMaterial = this._winterMaterial;
		return Task.CompletedTask;
	}

	// Token: 0x0600422C RID: 16940 RVA: 0x001A39D1 File Offset: 0x001A1BD1
	public Task LoadSpring()
	{
		this._loadedMaterial = this._springMaterial;
		return Task.CompletedTask;
	}

	// Token: 0x0600422D RID: 16941 RVA: 0x001A39E4 File Offset: 0x001A1BE4
	public Task LoadSpringEarly()
	{
		this._loadedMaterial = this._springEarlyMaterial;
		return Task.CompletedTask;
	}

	// Token: 0x0600422E RID: 16942 RVA: 0x001A39F7 File Offset: 0x001A1BF7
	public void Fix()
	{
		if (this._loadedMaterial != null)
		{
			this._loadedMaterial.Fix();
			return;
		}
		SeasonsMaterial.Logger.LogError("SeasonsMaterial name:" + base.name + " _loadedMaterial is null", new object[]
		{
			this
		});
	}

	// Token: 0x0600422F RID: 16943 RVA: 0x001A3A36 File Offset: 0x001A1C36
	public void Unload()
	{
		this._loadedMaterial = null;
	}

	// Token: 0x040035E6 RID: 13798
	[OdinSerialize]
	private GInterface45 _summerMaterial;

	// Token: 0x040035E7 RID: 13799
	[OdinSerialize]
	private GInterface41 _autumnMaterial;

	// Token: 0x040035E8 RID: 13800
	[OdinSerialize]
	private GInterface41 _autumnLateMaterial;

	// Token: 0x040035E9 RID: 13801
	[OdinSerialize]
	private GInterface46 _winterMaterial;

	// Token: 0x040035EA RID: 13802
	[OdinSerialize]
	private GInterface44 _springMaterial;

	// Token: 0x040035EB RID: 13803
	[OdinSerialize]
	private GInterface44 _springEarlyMaterial;

	// Token: 0x040035EC RID: 13804
	private GInterface42 _loadedMaterial;
}
