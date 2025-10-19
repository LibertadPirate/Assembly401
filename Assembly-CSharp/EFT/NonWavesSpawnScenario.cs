using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Bots;
using UnityEngine;

namespace EFT
{
	// Token: 0x02000FEB RID: 4075
	public class NonWavesSpawnScenario : MonoBehaviour
	{
		// Token: 0x06007E56 RID: 32342 RVA: 0x0046FCB4 File Offset: 0x0046DEB4
		public static NonWavesSpawnScenario smethod_0(AbstractGame game, LocationSettingsClass.Location location, BotsController botsController)
		{
			NonWavesSpawnScenario nonWavesSpawnScenario = game.gameObject.AddComponent<NonWavesSpawnScenario>();
			nonWavesSpawnScenario.abstractGame_0 = game;
			nonWavesSpawnScenario.location_0 = location;
			nonWavesSpawnScenario.gclass1876_0 = new GClass1876(location.NonWaveGroupScenario);
			nonWavesSpawnScenario.botsController_0 = botsController;
			nonWavesSpawnScenario.method_0();
			if (location.NewSpawn)
			{
				nonWavesSpawnScenario.method_1();
			}
			return nonWavesSpawnScenario;
		}

		// Token: 0x170012C1 RID: 4801
		// (get) Token: 0x06007E57 RID: 32343 RVA: 0x001CC54A File Offset: 0x001CA74A
		// (set) Token: 0x06007E58 RID: 32344 RVA: 0x001CC552 File Offset: 0x001CA752
		public WaveInfoClass[] GClass1879_0 { get; set; }

		// Token: 0x170012C2 RID: 4802
		// (get) Token: 0x06007E59 RID: 32345 RVA: 0x001CC55B File Offset: 0x001CA75B
		// (set) Token: 0x06007E5A RID: 32346 RVA: 0x001CC563 File Offset: 0x001CA763
		public bool Enabled { get; set; }

		// Token: 0x06007E5B RID: 32347 RVA: 0x001CC56C File Offset: 0x001CA76C
		public void Run()
		{
			if (this.location_0.NewSpawn && this.botsController_0 != null)
			{
				this.bool_1 = true;
				if (this.location_0.BotSpawnCountStep < 0)
				{
					this.location_0.BotSpawnCountStep = 0;
				}
			}
		}

		// Token: 0x170012C3 RID: 4803
		// (get) Token: 0x06007E5C RID: 32348 RVA: 0x0046FD08 File Offset: 0x0046DF08
		public int BotMax
		{
			get
			{
				BotsController botsController = this.botsController_0;
				bool flag;
				if (botsController == null)
				{
					flag = false;
				}
				else
				{
					BotsEventsController eventsController = botsController.EventsController;
					int? num;
					if (eventsController == null)
					{
						num = null;
					}
					else
					{
						BotHalloweenWithZombies botHalloweenWithZombies = eventsController.BotHalloweenWithZombies;
						num = ((botHalloweenWithZombies != null) ? new int?(botHalloweenWithZombies.InfectionPercentage) : null);
					}
					int? num2 = num;
					flag = (num2.GetValueOrDefault() > 0 & num2 != null);
				}
				if (flag)
				{
					return (int)((float)this.location_0.BotMax * (1f - this.location_0.Events.Halloween2024.CalcRealInfectionLevel()));
				}
				return this.location_0.BotMax;
			}
		}

		// Token: 0x06007E5D RID: 32349 RVA: 0x001CC5A4 File Offset: 0x001CA7A4
		public void Stop()
		{
			this.bool_1 = false;
		}

		// Token: 0x06007E5E RID: 32350 RVA: 0x0046FDA0 File Offset: 0x0046DFA0
		public void Update()
		{
			if (!this.bool_1)
			{
				return;
			}
			if (this.abstractGame_0.PastTime < (float)this.location_0.BotStart || this.abstractGame_0.PastTime > (float)this.location_0.BotStop)
			{
				return;
			}
			if (this.nullable_0 == null || this.nullable_0.Value <= this.abstractGame_0.PastTime)
			{
				this.bool_2 = !this.bool_2;
				this.nullable_0 = new float?(this.abstractGame_0.PastTime + (this.bool_2 ? GClass856.Random((float)this.location_0.BotSpawnTimeOnMin, (float)this.location_0.BotSpawnTimeOnMax) : GClass856.Random((float)this.location_0.BotSpawnTimeOffMin, (float)this.location_0.BotSpawnTimeOffMax)));
			}
			if (!this.bool_2)
			{
				return;
			}
			if (this.abstractGame_0.PastTime - this.float_0 < this.float_2)
			{
				return;
			}
			this.float_0 = this.abstractGame_0.PastTime;
			int num = this.BotMax - this.botsController_0.AliveLoadingDelayedBotsCount;
			if (this.bool_0)
			{
				if (num < this.location_0.BotSpawnCountStep)
				{
					return;
				}
				this.float_2 = 10f;
				this.bool_0 = false;
			}
			else if (num <= 0)
			{
				if (!this.bool_0)
				{
					this.float_2 = (float)this.location_0.BotSpawnPeriodCheck;
					if (this.float_2 < 10f)
					{
						this.float_2 = 10f;
					}
					this.bool_0 = (this.BotMax - this.botsController_0.AliveAndLoadingBotsCount <= 0);
				}
				return;
			}
			num = this.gclass1876_0.TrySpawn(num, this.botsController_0, this.gclass1881_0);
			for (int i = 0; i < num; i++)
			{
				WildSpawnType role = this.gclass1881_1.Random();
				BotDifficulty botDifficulty = this.gclass1881_0.Random();
				BotProfileDataClass data = new BotProfileDataClass(EPlayerSide.Savage, role, botDifficulty, 0f, null, false);
				this.botsController_0.ActivateBotsWithoutWave(1, data);
			}
		}

		// Token: 0x06007E5F RID: 32351 RVA: 0x0046FFA4 File Offset: 0x0046E1A4
		public void method_0()
		{
			this.gclass1881_0 = new GClass1881<BotDifficulty>(new KeyValuePair<BotDifficulty, float>[]
			{
				new KeyValuePair<BotDifficulty, float>(BotDifficulty.easy, (float)this.location_0.BotEasy),
				new KeyValuePair<BotDifficulty, float>(BotDifficulty.normal, (float)this.location_0.BotNormal),
				new KeyValuePair<BotDifficulty, float>(BotDifficulty.hard, (float)this.location_0.BotHard),
				new KeyValuePair<BotDifficulty, float>(BotDifficulty.impossible, (float)this.location_0.BotImpossible)
			});
			this.gclass1881_1 = new GClass1881<WildSpawnType>(new KeyValuePair<WildSpawnType, float>[]
			{
				new KeyValuePair<WildSpawnType, float>(WildSpawnType.assault, (float)this.location_0.BotAssault),
				new KeyValuePair<WildSpawnType, float>(WildSpawnType.marksman, (float)this.location_0.BotMarksman)
			});
		}

		// Token: 0x06007E60 RID: 32352 RVA: 0x001CC5AD File Offset: 0x001CA7AD
		public void method_1()
		{
			this.Enabled = true;
			if (this.gclass1881_1.Count == 0)
			{
				this.gclass1881_1.Add(1f, WildSpawnType.assault);
			}
			int botMax = this.BotMax;
			this.method_2();
		}

		// Token: 0x06007E61 RID: 32353 RVA: 0x0047006C File Offset: 0x0046E26C
		public void method_2()
		{
			List<WaveInfoClass> list = new List<WaveInfoClass>();
			for (int i = 0; i < this.BotMax; i++)
			{
				WaveInfoClass item = new WaveInfoClass(2, this.gclass1881_1.Random(), this.gclass1881_0.Random());
				list.Add(item);
			}
			List<WildSpawnType> list2 = new List<WildSpawnType>
			{
				WildSpawnType.assault,
				WildSpawnType.marksman
			};
			foreach (KeyValuePair<float, BotDifficulty> keyValuePair in this.gclass1881_0)
			{
				foreach (WildSpawnType roleType in list2)
				{
					WaveInfoClass item2 = new WaveInfoClass(2, roleType, keyValuePair.Value);
					list.Add(item2);
				}
			}
			list.Add(new WaveInfoClass(8, WildSpawnType.assault, BotDifficulty.normal));
			list.Add(new WaveInfoClass(3, WildSpawnType.marksman, BotDifficulty.normal));
			this.GClass1879_0 = list.ToArray();
		}

		// Token: 0x06007E62 RID: 32354 RVA: 0x00470184 File Offset: 0x0046E384
		public void ImplementWaveSettings(WavesSettings wavesSettings)
		{
			switch (wavesSettings.BotDifficulty)
			{
			default:
				this.gclass1881_0 = new GClass1881<BotDifficulty>(new KeyValuePair<BotDifficulty, float>[]
				{
					new KeyValuePair<BotDifficulty, float>(BotDifficulty.easy, (float)this.location_0.BotEasy),
					new KeyValuePair<BotDifficulty, float>(BotDifficulty.normal, (float)this.location_0.BotNormal),
					new KeyValuePair<BotDifficulty, float>(BotDifficulty.hard, (float)this.location_0.BotHard),
					new KeyValuePair<BotDifficulty, float>(BotDifficulty.impossible, (float)this.location_0.BotImpossible)
				});
				break;
			case EBotDifficulty.Easy:
				this.gclass1881_0 = new GClass1881<BotDifficulty>(Array.Empty<KeyValuePair<BotDifficulty, float>>())
				{
					{
						1f,
						BotDifficulty.easy
					}
				};
				break;
			case EBotDifficulty.Medium:
				this.gclass1881_0 = new GClass1881<BotDifficulty>(Array.Empty<KeyValuePair<BotDifficulty, float>>())
				{
					{
						1f,
						BotDifficulty.normal
					}
				};
				break;
			case EBotDifficulty.Hard:
				this.gclass1881_0 = new GClass1881<BotDifficulty>(Array.Empty<KeyValuePair<BotDifficulty, float>>())
				{
					{
						1f,
						BotDifficulty.hard
					}
				};
				break;
			case EBotDifficulty.Impossible:
				this.gclass1881_0 = new GClass1881<BotDifficulty>(Array.Empty<KeyValuePair<BotDifficulty, float>>())
				{
					{
						1f,
						BotDifficulty.impossible
					}
				};
				break;
			case EBotDifficulty.Random:
				this.gclass1881_0 = new GClass1881<BotDifficulty>(new KeyValuePair<BotDifficulty, float>[]
				{
					new KeyValuePair<BotDifficulty, float>(BotDifficulty.easy, GClass856.Random(0f, 1f)),
					new KeyValuePair<BotDifficulty, float>(BotDifficulty.normal, GClass856.Random(0f, 1f)),
					new KeyValuePair<BotDifficulty, float>(BotDifficulty.hard, GClass856.Random(0f, 1f)),
					new KeyValuePair<BotDifficulty, float>(BotDifficulty.impossible, GClass856.Random(0f, 1f))
				});
				break;
			}
			this.method_2();
		}

		// Token: 0x04006AFE RID: 27390
		private AbstractGame abstractGame_0;

		// Token: 0x04006AFF RID: 27391
		private LocationSettingsClass.Location location_0;

		// Token: 0x04006B00 RID: 27392
		private BotsController botsController_0;

		// Token: 0x04006B01 RID: 27393
		private GClass1881<BotDifficulty> gclass1881_0;

		// Token: 0x04006B02 RID: 27394
		private GClass1881<WildSpawnType> gclass1881_1;

		// Token: 0x04006B03 RID: 27395
		private GClass1876 gclass1876_0;

		// Token: 0x04006B04 RID: 27396
		private bool bool_0;

		// Token: 0x04006B05 RID: 27397
		private bool bool_1;

		// Token: 0x04006B06 RID: 27398
		private bool bool_2;

		// Token: 0x04006B07 RID: 27399
		private float? nullable_0;

		// Token: 0x04006B08 RID: 27400
		private float float_0;

		// Token: 0x04006B09 RID: 27401
		private const float float_1 = 10f;

		// Token: 0x04006B0A RID: 27402
		private float float_2 = 10f;

		// Token: 0x04006B0B RID: 27403
		[CompilerGenerated]
		private WaveInfoClass[] gclass1879_0;

		// Token: 0x04006B0C RID: 27404
		[CompilerGenerated]
		private bool bool_3;
	}
}
