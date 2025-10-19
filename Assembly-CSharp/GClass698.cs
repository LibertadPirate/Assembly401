using System;
using System.Text;
using EFT;
using EFT.Game.Spawning;

// Token: 0x0200059F RID: 1439
public class GClass698
{
	// Token: 0x06002F37 RID: 12087 RVA: 0x00195EEA File Offset: 0x001940EA
	public GClass698(ISpawnPoint sp)
	{
		this.SpawnPoint = sp;
	}

	// Token: 0x06002F38 RID: 12088 RVA: 0x0032F794 File Offset: 0x0032D994
	public string DebugInfo()
	{
		StringBuilder stringBuilder = new StringBuilder("Id:" + this.SpawnPoint.Id);
		stringBuilder.Append(string.Format("Time:{0} ", this.Time));
		stringBuilder.Append(string.Format("ProfileDataSide:{0} ", this.ProfileDataSide));
		stringBuilder.Append(string.Format("IsValid:{0} ", this.IsValid));
		return stringBuilder.ToString();
	}

	// Token: 0x04002521 RID: 9505
	public EPlayerSide? ProfileDataSide;

	// Token: 0x04002522 RID: 9506
	public ISpawnPoint SpawnPoint;

	// Token: 0x04002523 RID: 9507
	public float Time;

	// Token: 0x04002524 RID: 9508
	public bool IsValid;
}
