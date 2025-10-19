using System;
using System.Threading.Tasks;
using GPUInstancer;
using UnityEngine;

// Token: 0x020007D2 RID: 2002
public class SeasonsMaterialsGrassInitialization : MonoBehaviour, GInterface43
{
	// Token: 0x17000A4B RID: 2635
	// (get) Token: 0x06004248 RID: 16968 RVA: 0x001A3B41 File Offset: 0x001A1D41
	public static LoggerClass LoggerClass
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x06004249 RID: 16969 RVA: 0x00375584 File Offset: 0x00373784
	public void Start()
	{
		SeasonsMaterialsFixer instance = MonoBehaviourSingleton<SeasonsMaterialsFixer>.Instance;
		if (instance != null)
		{
			instance.Add(this);
			return;
		}
		SeasonsMaterialsGrassInitialization.LoggerClass.LogError("Can't find SeasonsMaterialsFixer.Instance", Array.Empty<object>());
	}

	// Token: 0x0600424A RID: 16970 RVA: 0x003755BC File Offset: 0x003737BC
	public void OnDestroy()
	{
		SeasonsMaterialsFixer instance = MonoBehaviourSingleton<SeasonsMaterialsFixer>.Instance;
		if (instance != null)
		{
			instance.Remove(this);
		}
	}

	// Token: 0x0600424B RID: 16971 RVA: 0x001A3B48 File Offset: 0x001A1D48
	public Task LoadSummer()
	{
		this.eseason_0 = ESeason.Summer;
		return Task.CompletedTask;
	}

	// Token: 0x0600424C RID: 16972 RVA: 0x001A3B56 File Offset: 0x001A1D56
	public Task LoadWinter()
	{
		this.eseason_0 = ESeason.Winter;
		return Task.CompletedTask;
	}

	// Token: 0x0600424D RID: 16973 RVA: 0x001A3B64 File Offset: 0x001A1D64
	public Task LoadSpring()
	{
		this.eseason_0 = ESeason.Spring;
		return Task.CompletedTask;
	}

	// Token: 0x0600424E RID: 16974 RVA: 0x001A3B72 File Offset: 0x001A1D72
	public Task LoadSpringEarly()
	{
		this.eseason_0 = ESeason.SpringEarly;
		return Task.CompletedTask;
	}

	// Token: 0x0600424F RID: 16975 RVA: 0x001A3B80 File Offset: 0x001A1D80
	public Task LoadAutumn()
	{
		this.eseason_0 = ESeason.Autumn;
		return Task.CompletedTask;
	}

	// Token: 0x06004250 RID: 16976 RVA: 0x001A3B8E File Offset: 0x001A1D8E
	public Task LoadAutumnLate()
	{
		this.eseason_0 = ESeason.AutumnLate;
		return Task.CompletedTask;
	}

	// Token: 0x06004251 RID: 16977 RVA: 0x001A3B9C File Offset: 0x001A1D9C
	public void Fix()
	{
		if (this.GrassInitialization != null)
		{
			this.GrassInitialization.method_0(this.eseason_0);
			return;
		}
		SeasonsMaterialsGrassInitialization.LoggerClass.LogError("Can't find GrassInitialization", new object[]
		{
			this
		});
	}

	// Token: 0x06004252 RID: 16978 RVA: 0x001A3BD7 File Offset: 0x001A1DD7
	public void Unload()
	{
	}

	// Token: 0x040035F1 RID: 13809
	private ESeason eseason_0;

	// Token: 0x040035F2 RID: 13810
	public GrassInitialization GrassInitialization;
}
