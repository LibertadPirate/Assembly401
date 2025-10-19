using System;
using EFT.Animals;
using UnityEngine;

// Token: 0x0200050B RID: 1291
public class BirdCurveBrainSystem : ComponentSystem<BirdCurveBrain, BirdCurveBrainSystem>
{
	// Token: 0x17000746 RID: 1862
	// (get) Token: 0x06002ABA RID: 10938 RVA: 0x00193192 File Offset: 0x00191392
	public override bool HasUpdate
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000747 RID: 1863
	// (get) Token: 0x06002ABB RID: 10939 RVA: 0x00193195 File Offset: 0x00191395
	public override bool HasLateUpdate
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06002ABC RID: 10940 RVA: 0x00193198 File Offset: 0x00191398
	public override void UpdateComponent(BirdCurveBrain component)
	{
		component.ManualUpdate(Time.deltaTime);
	}

	// Token: 0x06002ABD RID: 10941 RVA: 0x001931A5 File Offset: 0x001913A5
	public override void LateUpdateComponent(BirdCurveBrain component)
	{
		throw new NotImplementedException();
	}
}
