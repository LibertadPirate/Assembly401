using System;
using EFT;
using UnityEngine;

// Token: 0x02000FEA RID: 4074
public class GClass1876
{
	// Token: 0x06007E53 RID: 32339 RVA: 0x001CC528 File Offset: 0x001CA728
	public GClass1876(NonWaveGroupScenarioData data)
	{
		if (data == null)
		{
			data = new NonWaveGroupScenarioData();
			data.Enabled = false;
		}
		this._data = data;
	}

	// Token: 0x06007E54 RID: 32340 RVA: 0x0046FBCC File Offset: 0x0046DDCC
	public int TrySpawn(int botFreeSlotsCount, BotsController botsController, GClass1881<BotDifficulty> botDifficultiesWights)
	{
		if (this._data.Enabled && botFreeSlotsCount >= this._data.MinToBeGroup)
		{
			int num = (int)((float)botFreeSlotsCount / (float)this._data.MaxToBeGroup);
			if (num < 1)
			{
				num = 1;
			}
			for (int i = 0; i < num; i++)
			{
				if (GClass856.IsTrue100(this._data.Chance))
				{
					int num2 = GClass856.RandomInclude(this._data.MinToBeGroup, Mathf.Min(botFreeSlotsCount, this._data.MaxToBeGroup));
					botFreeSlotsCount -= num2;
					this.method_0(num2, botsController, botDifficultiesWights);
					break;
				}
			}
		}
		return botFreeSlotsCount;
	}

	// Token: 0x06007E55 RID: 32341 RVA: 0x0046FC60 File Offset: 0x0046DE60
	public void method_0(int groupSize, BotsController botsController, GClass1881<BotDifficulty> botDifficultiesWights)
	{
		BotDifficulty botDifficulty = botDifficultiesWights.Random();
		BotProfileDataClass botProfileDataClass = new BotProfileDataClass(EPlayerSide.Savage, WildSpawnType.assault, botDifficulty, 0f, null, false);
		if (botProfileDataClass.SpawnParams == null)
		{
			botProfileDataClass.SpawnParams = new BotSpawnParams();
		}
		botProfileDataClass.SpawnParams.ShallBeGroup = new ShallBeGroupParams(true, true, groupSize);
		botsController.ActivateBotsWithoutWave(groupSize, botProfileDataClass);
	}

	// Token: 0x04006AFD RID: 27389
	public NonWaveGroupScenarioData _data;
}
