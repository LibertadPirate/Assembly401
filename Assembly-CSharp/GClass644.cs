using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200051B RID: 1307
public class GClass644
{
	// Token: 0x06002B27 RID: 11047 RVA: 0x00323B90 File Offset: 0x00321D90
	public void InitRoundsPause(float time)
	{
		this.pauseBetweenRoundsTime = time;
		this.pauseBetweenRoundsTimeElapsed = 0f;
		this.shotsCountCurrent = 0;
		this.pauseBetweenRoundOn = true;
		this.shellingNotifySended = false;
		this.remainingTime = this.pauseBetweenRoundsTime;
		this.roundsCountCurrent++;
	}

	// Token: 0x06002B28 RID: 11048 RVA: 0x00323BE0 File Offset: 0x00321DE0
	public void CalculateRoundsPause()
	{
		if (this.pauseBetweenRoundOn)
		{
			if (this.pauseBetweenRoundsTimeElapsed < this.pauseBetweenRoundsTime)
			{
				this.pauseBetweenRoundsTimeElapsed += Time.deltaTime;
				this.remainingTime = this.pauseBetweenRoundsTime - this.pauseBetweenRoundsTimeElapsed;
				return;
			}
			this.pauseBetweenRoundOn = false;
			this.remainingTime = 0f;
			this.shotsCountCurrent = 0;
			this.pauseBetweenRoundsTimeElapsed = 0f;
		}
	}

	// Token: 0x06002B29 RID: 11049 RVA: 0x00193570 File Offset: 0x00191770
	public void InitShotPause(float time)
	{
		this.pauseBetweenShotsTime = time;
		this.pauseBetweenShotsTimeElapsed = 0f;
		this.pauseBetweenShotOn = true;
		this.shotsCountCurrent++;
	}

	// Token: 0x06002B2A RID: 11050 RVA: 0x00193599 File Offset: 0x00191799
	public void CalculateShotsPause()
	{
		if (this.pauseBetweenShotOn)
		{
			if (this.pauseBetweenShotsTimeElapsed < this.pauseBetweenShotsTime)
			{
				this.pauseBetweenShotsTimeElapsed += Time.deltaTime;
				return;
			}
			this.pauseBetweenShotOn = false;
		}
	}

	// Token: 0x06002B2B RID: 11051 RVA: 0x00323C50 File Offset: 0x00321E50
	public void RefreshProcess()
	{
		this.roundsCountCurrent = 0;
		this.shotsCountCurrent = 0;
		this.pauseBetweenShotOn = false;
		this.pauseBetweenRoundOn = false;
		this.shellingNotifySended = false;
		this.pauseBetweenShotsTimeElapsed = 0f;
		this.pauseBetweenRoundsTimeElapsed = 0f;
		this.remainingTime = this.pauseBetweenRoundsTime;
		this.PlayersInAlertZone.Clear();
	}

	// Token: 0x0400225F RID: 8799
	public int roundsCountTarget;

	// Token: 0x04002260 RID: 8800
	public int roundsCountCurrent;

	// Token: 0x04002261 RID: 8801
	public int shotsCountTarget;

	// Token: 0x04002262 RID: 8802
	public int shotsCountCurrent;

	// Token: 0x04002263 RID: 8803
	public float pauseBetweenShotsTime;

	// Token: 0x04002264 RID: 8804
	public float pauseBetweenShotsTimeElapsed;

	// Token: 0x04002265 RID: 8805
	public float pauseBetweenRoundsTime;

	// Token: 0x04002266 RID: 8806
	public float pauseBetweenRoundsTimeElapsed;

	// Token: 0x04002267 RID: 8807
	public float remainingTime;

	// Token: 0x04002268 RID: 8808
	public bool pauseBetweenShotOn;

	// Token: 0x04002269 RID: 8809
	public bool pauseBetweenRoundOn;

	// Token: 0x0400226A RID: 8810
	public bool shellingNotifySended;

	// Token: 0x0400226B RID: 8811
	public int shellingBrigadeID;

	// Token: 0x0400226C RID: 8812
	public List<Vector3> ShellingPoints = new List<Vector3>();

	// Token: 0x0400226D RID: 8813
	public List<Vector2> BoundsPoints = new List<Vector2>();

	// Token: 0x0400226E RID: 8814
	public Dictionary<int, GClass642> PlayersInAlertZone = new Dictionary<int, GClass642>();
}
