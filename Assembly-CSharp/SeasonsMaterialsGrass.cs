using System;
using System.Threading.Tasks;
using GPUInstancer;
using UnityEngine;

// Token: 0x020007D1 RID: 2001
[CreateAssetMenu(menuName = "Seasons/SeasonsMaterialsGrass")]
[Serializable]
public class SeasonsMaterialsGrass : ScriptableObject, GInterface43
{
	// Token: 0x17000A4A RID: 2634
	// (get) Token: 0x0600423E RID: 16958 RVA: 0x001A3AC4 File Offset: 0x001A1CC4
	public static LoggerClass Logger
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x0600423F RID: 16959 RVA: 0x001A3ACB File Offset: 0x001A1CCB
	public virtual Task LoadSummer()
	{
		return this.SeasonsGrass.LoadSummer();
	}

	// Token: 0x06004240 RID: 16960 RVA: 0x001A3AD8 File Offset: 0x001A1CD8
	public virtual Task LoadWinter()
	{
		return this.SeasonsGrass.LoadWinter();
	}

	// Token: 0x06004241 RID: 16961 RVA: 0x001A3AE5 File Offset: 0x001A1CE5
	public virtual Task LoadSpring()
	{
		return this.SeasonsGrass.LoadSpring();
	}

	// Token: 0x06004242 RID: 16962 RVA: 0x001A3AF2 File Offset: 0x001A1CF2
	public virtual Task LoadSpringEarly()
	{
		return this.SeasonsGrass.LoadSpringEarly();
	}

	// Token: 0x06004243 RID: 16963 RVA: 0x001A3AFF File Offset: 0x001A1CFF
	public virtual Task LoadAutumn()
	{
		return this.SeasonsGrass.LoadAutumn();
	}

	// Token: 0x06004244 RID: 16964 RVA: 0x001A3B0C File Offset: 0x001A1D0C
	public virtual Task LoadAutumnLate()
	{
		return this.SeasonsGrass.LoadAutumnLate();
	}

	// Token: 0x06004245 RID: 16965 RVA: 0x001A3B19 File Offset: 0x001A1D19
	public virtual void Fix()
	{
		this.SeasonsGrass.Fix(this.Prototype);
	}

	// Token: 0x06004246 RID: 16966 RVA: 0x001A3B2C File Offset: 0x001A1D2C
	public virtual void Unload()
	{
		this.SeasonsGrass.Unload();
	}

	// Token: 0x040035EF RID: 13807
	public GPUInstancerDetailPrototype Prototype;

	// Token: 0x040035F0 RID: 13808
	public SeasonsGrass SeasonsGrass;
}
