using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using EFT.Counters;
using EFT.Interactive;
using UnityEngine;

namespace CommonAssets.Scripts.Game
{
	// Token: 0x02000E3D RID: 3645
	public class EndByExitTrigerScenario : MonoBehaviour
	{
		// Token: 0x0600714F RID: 29007 RVA: 0x001C407E File Offset: 0x001C227E
		public static EndByExitTrigerScenario Create(EndByExitTrigerScenario.GInterface146 game)
		{
			EndByExitTrigerScenario endByExitTrigerScenario = game.gameObject.AddComponent<EndByExitTrigerScenario>();
			endByExitTrigerScenario.ginterface146_0 = game;
			return endByExitTrigerScenario;
		}

		// Token: 0x06007150 RID: 29008 RVA: 0x0044BFC8 File Offset: 0x0044A1C8
		public void Run()
		{
			ExfiltrationControllerClass instance = ExfiltrationControllerClass.Instance;
			this.exfiltrationPoint_0 = instance.ExfiltrationPoints.Concat(instance.ScavExfiltrationPoints).Concat(instance.SecretExfiltrationPoints).ToArray<ExfiltrationPoint>();
			ExfiltrationControllerClass.Instance.LogDebug("EndByExitTrigerScenario:Run; _exitTriggers:{0}", new object[]
			{
				this.exfiltrationPoint_0.Length
			});
			foreach (ExfiltrationPoint exfiltrationPoint in this.exfiltrationPoint_0)
			{
				exfiltrationPoint.OnStartExtraction = (Action<ExfiltrationPoint, Player>)Delegate.Combine(exfiltrationPoint.OnStartExtraction, new Action<ExfiltrationPoint, Player>(this.method_0));
				exfiltrationPoint.OnCancelExtraction = (Action<ExfiltrationPoint, Player>)Delegate.Combine(exfiltrationPoint.OnCancelExtraction, new Action<ExfiltrationPoint, Player>(this.method_1));
				exfiltrationPoint.OnStatusChanged += this.method_2;
			}
		}

		// Token: 0x06007151 RID: 29009 RVA: 0x0044C094 File Offset: 0x0044A294
		public void Stop()
		{
			ExfiltrationControllerClass.Instance.LogDebug("EndByExitTrigerScenario:Stop", Array.Empty<object>());
			ExfiltrationPoint[] array = Interlocked.Exchange<ExfiltrationPoint[]>(ref this.exfiltrationPoint_0, null);
			if (array == null)
			{
				return;
			}
			this.list_2.Clear();
			foreach (ExfiltrationPoint exfiltrationPoint in array)
			{
				exfiltrationPoint.OnStartExtraction = (Action<ExfiltrationPoint, Player>)Delegate.Remove(exfiltrationPoint.OnStartExtraction, new Action<ExfiltrationPoint, Player>(this.method_0));
				exfiltrationPoint.OnCancelExtraction = (Action<ExfiltrationPoint, Player>)Delegate.Remove(exfiltrationPoint.OnCancelExtraction, new Action<ExfiltrationPoint, Player>(this.method_1));
				exfiltrationPoint.OnStatusChanged -= this.method_2;
				exfiltrationPoint.Disable();
			}
		}

		// Token: 0x06007152 RID: 29010 RVA: 0x0044C140 File Offset: 0x0044A340
		public void method_0(ExfiltrationPoint trigger, Player player)
		{
			EndByExitTrigerScenario.Class985 @class = new EndByExitTrigerScenario.Class985();
			@class.player = player;
			if (this.ginterface146_0.Status != GameStatus.Started && this.ginterface146_0.Status != GameStatus.SoftStopping)
			{
				ExfiltrationControllerClass.Instance.LogDebug("Extraction attempt while _game.Status is {0}", new object[]
				{
					this.ginterface146_0.Status
				});
				return;
			}
			if (this.list_0.All(new Func<EndByExitTrigerScenario.Class984, bool>(@class.method_0)))
			{
				this.list_0.Add(new EndByExitTrigerScenario.Class984(@class.player, trigger, this.ginterface146_0.PastTime));
				ExfiltrationControllerClass.Instance.LogDebug("Started escape for {0}({1}) on {2} point. _game.PastTime:{3}", new object[]
				{
					@class.player.Profile.Nickname,
					@class.player.Profile.Info.EntryPoint,
					trigger.Settings.Name,
					this.ginterface146_0.PastTime
				});
			}
		}

		// Token: 0x06007153 RID: 29011 RVA: 0x0044C240 File Offset: 0x0044A440
		public void method_1(ExfiltrationPoint trigger, Player player)
		{
			EndByExitTrigerScenario.Class986 @class = new EndByExitTrigerScenario.Class986();
			@class.player = player;
			if (this.ginterface146_0.Status != GameStatus.Started && this.ginterface146_0.Status != GameStatus.SoftStopping)
			{
				return;
			}
			EndByExitTrigerScenario.Class984 class2 = this.list_0.FirstOrDefault(new Func<EndByExitTrigerScenario.Class984, bool>(@class.method_0));
			if (class2 != null)
			{
				this.list_0.Remove(class2);
			}
		}

		// Token: 0x06007154 RID: 29012 RVA: 0x0044C2A0 File Offset: 0x0044A4A0
		public void method_2(ExfiltrationPoint point, EExfiltrationStatus prevStatus)
		{
			bool flag = this.list_2.Contains(point);
			if (flag && point.Status != EExfiltrationStatus.Countdown)
			{
				point.ExfiltrationStartTime = -1E-45f;
				this.list_2.Remove(point);
			}
			if (!flag && point.Status == EExfiltrationStatus.Countdown)
			{
				if (point.ExfiltrationStartTime <= 0f)
				{
					point.ExfiltrationStartTime = this.ginterface146_0.PastTime;
				}
				this.list_2.Add(point);
			}
		}

		// Token: 0x06007155 RID: 29013 RVA: 0x0044C314 File Offset: 0x0044A514
		public void Update()
		{
			if (this.exfiltrationPoint_0 == null)
			{
				return;
			}
			for (int i = this.list_0.Count - 1; i > -1; i--)
			{
				EndByExitTrigerScenario.Class984 @class = this.list_0[i];
				if (@class.StartTime + @class.Trigger.Settings.ExfiltrationTime - this.ginterface146_0.PastTime <= 0f)
				{
					this.list_0.Remove(@class);
					this.list_1.Add(new ValueTuple<Player, string, IEnumerable<IExfiltrationRequirement>>(@class.Player, @class.Trigger.Settings.Name, @class.Trigger.Requirements));
				}
			}
			for (int j = this.list_2.Count - 1; j >= 0; j--)
			{
				ExfiltrationPoint exfiltrationPoint = this.list_2[j];
				if (this.ginterface146_0.PastTime - exfiltrationPoint.ExfiltrationStartTime > exfiltrationPoint.Settings.ExfiltrationTime)
				{
					foreach (Player player in exfiltrationPoint.Entered.ToArray<Player>())
					{
						bool flag = !exfiltrationPoint.UnmetRequirements(player).Any<ExfiltrationRequirement>();
						if (player != null && player.HealthController.IsAlive && flag)
						{
							this.list_1.Add(new ValueTuple<Player, string, IEnumerable<IExfiltrationRequirement>>(player, exfiltrationPoint.Settings.Name, exfiltrationPoint.Requirements));
						}
					}
					exfiltrationPoint.SetStatusLogged(exfiltrationPoint.Reusable ? EExfiltrationStatus.UncompleteRequirements : EExfiltrationStatus.NotPresent, "EndByExitTriggerScenario:168");
				}
			}
			BackendConfigSettingsClass.GClass1720.GClass1726 matchEnd = Singleton<BackendConfigSettingsClass>.Instance.Experience.MatchEnd;
			foreach (ValueTuple<Player, string, IEnumerable<IExfiltrationRequirement>> valueTuple in this.list_1)
			{
				Player item = valueTuple.Item1;
				string item2 = valueTuple.Item2;
				GClass2266 gclass = item.StatisticsManager as GClass2266;
				if (gclass != null)
				{
					gclass.ConsumeExperience();
				}
				ExitStatus exitStatus = (item.Profile.EftStats.SessionCounters.GetAllInt(new object[]
				{
					CounterTag.Exp
				}) > matchEnd.SurvivedExpRequirement || this.ginterface146_0.PastTime > (float)matchEnd.SurvivedTimeRequirement) ? ExitStatus.Survived : ExitStatus.Runner;
				this.ginterface146_0.StopSession(item.ProfileId, exitStatus, item2);
			}
			this.list_1.Clear();
		}

		// Token: 0x04006237 RID: 25143
		private EndByExitTrigerScenario.GInterface146 ginterface146_0;

		// Token: 0x04006238 RID: 25144
		private ExfiltrationPoint[] exfiltrationPoint_0;

		// Token: 0x04006239 RID: 25145
		private readonly List<EndByExitTrigerScenario.Class984> list_0 = new List<EndByExitTrigerScenario.Class984>();

		// Token: 0x0400623A RID: 25146
		private readonly List<ValueTuple<Player, string, IEnumerable<IExfiltrationRequirement>>> list_1 = new List<ValueTuple<Player, string, IEnumerable<IExfiltrationRequirement>>>();

		// Token: 0x0400623B RID: 25147
		private readonly List<ExfiltrationPoint> list_2 = new List<ExfiltrationPoint>();

		// Token: 0x02002810 RID: 10256
		public class Class984
		{
			// Token: 0x06011EC9 RID: 73417 RVA: 0x0023AD3D File Offset: 0x00238F3D
			public Class984(Player player, ExfiltrationPoint trigger, float startTime)
			{
				this.Player = player;
				this.Trigger = trigger;
				this.StartTime = startTime;
			}

			// Token: 0x0400E728 RID: 59176
			public readonly Player Player;

			// Token: 0x0400E729 RID: 59177
			public readonly ExfiltrationPoint Trigger;

			// Token: 0x0400E72A RID: 59178
			public readonly float StartTime;
		}

		// Token: 0x02002811 RID: 10257
		public interface GInterface146 : IGame
		{
			// Token: 0x06011ECA RID: 73418
			void StopSession(string profileId, ExitStatus exitStatus, string exitName);
		}

		// Token: 0x02002812 RID: 10258
		[CompilerGenerated]
		public class Class985
		{
			// Token: 0x06011ECC RID: 73420 RVA: 0x0023AD62 File Offset: 0x00238F62
			public bool method_0(EndByExitTrigerScenario.Class984 x)
			{
				return x.Player != this.player;
			}

			// Token: 0x0400E72B RID: 59179
			public Player player;
		}

		// Token: 0x02002813 RID: 10259
		[CompilerGenerated]
		public class Class986
		{
			// Token: 0x06011ECE RID: 73422 RVA: 0x0023AD7D File Offset: 0x00238F7D
			public bool method_0(EndByExitTrigerScenario.Class984 x)
			{
				return x.Player == this.player;
			}

			// Token: 0x0400E72C RID: 59180
			public Player player;
		}
	}
}
