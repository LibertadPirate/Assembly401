using System;
using System.Threading.Tasks;
using UnityEngine;

// Token: 0x020007D3 RID: 2003
[CreateAssetMenu(menuName = "Seasons/SeasonsMaterialsGrassStub")]
[Serializable]
public class SeasonsMaterialsGrassStub : SeasonsMaterialsGrass
{
	// Token: 0x06004254 RID: 16980 RVA: 0x001A3BE1 File Offset: 0x001A1DE1
	public override Task LoadSummer()
	{
		return Task.CompletedTask;
	}

	// Token: 0x06004255 RID: 16981 RVA: 0x001A3BE8 File Offset: 0x001A1DE8
	public override Task LoadWinter()
	{
		return Task.CompletedTask;
	}

	// Token: 0x06004256 RID: 16982 RVA: 0x001A3BEF File Offset: 0x001A1DEF
	public override Task LoadSpringEarly()
	{
		return Task.CompletedTask;
	}

	// Token: 0x06004257 RID: 16983 RVA: 0x001A3BF6 File Offset: 0x001A1DF6
	public override Task LoadSpring()
	{
		return Task.CompletedTask;
	}

	// Token: 0x06004258 RID: 16984 RVA: 0x001A3BFD File Offset: 0x001A1DFD
	public override Task LoadAutumn()
	{
		return Task.CompletedTask;
	}

	// Token: 0x06004259 RID: 16985 RVA: 0x001A3C04 File Offset: 0x001A1E04
	public override Task LoadAutumnLate()
	{
		return Task.CompletedTask;
	}

	// Token: 0x0600425A RID: 16986 RVA: 0x001A3C0B File Offset: 0x001A1E0B
	public override void Fix()
	{
	}

	// Token: 0x0600425B RID: 16987 RVA: 0x001A3C0D File Offset: 0x001A1E0D
	public override void Unload()
	{
	}
}
