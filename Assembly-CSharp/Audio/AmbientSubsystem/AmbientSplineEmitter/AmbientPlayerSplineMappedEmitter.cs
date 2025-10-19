using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace Audio.AmbientSubsystem.AmbientSplineEmitter
{
	// Token: 0x02000B89 RID: 2953
	public class AmbientPlayerSplineMappedEmitter : AbstractSplineMappedEmitter
	{
		// Token: 0x17000D4F RID: 3407
		// (get) Token: 0x06005C9C RID: 23708 RVA: 0x001B615A File Offset: 0x001B435A
		// (set) Token: 0x06005C9D RID: 23709 RVA: 0x001B6162 File Offset: 0x001B4362
		public override Vector3 EmitterPosition { get; set; }

		// Token: 0x06005C9E RID: 23710 RVA: 0x003F3C14 File Offset: 0x003F1E14
		public override void OnAwake()
		{
			this._soundPlayer.Played += this.method_0;
			this._soundPlayer.Stopped += this.method_1;
			this._soundPlayer.StartPlay += this.method_2;
			this.transform_0 = this._soundPlayer.transform;
			base.OnAwake();
		}

		// Token: 0x06005C9F RID: 23711 RVA: 0x001B616B File Offset: 0x001B436B
		public void method_0()
		{
			Action action = this.action_1;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x06005CA0 RID: 23712 RVA: 0x001B617D File Offset: 0x001B437D
		public void method_1()
		{
			Action action = this.action_2;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x06005CA1 RID: 23713 RVA: 0x001B618F File Offset: 0x001B438F
		public void method_2()
		{
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x1400011B RID: 283
		// (add) Token: 0x06005CA2 RID: 23714 RVA: 0x003F3C80 File Offset: 0x003F1E80
		// (remove) Token: 0x06005CA3 RID: 23715 RVA: 0x003F3CB8 File Offset: 0x003F1EB8
		public override event Action StartEmit
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1400011C RID: 284
		// (add) Token: 0x06005CA4 RID: 23716 RVA: 0x003F3CF0 File Offset: 0x003F1EF0
		// (remove) Token: 0x06005CA5 RID: 23717 RVA: 0x003F3D28 File Offset: 0x003F1F28
		public override event Action Emitted
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_1;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_1;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1400011D RID: 285
		// (add) Token: 0x06005CA6 RID: 23718 RVA: 0x003F3D60 File Offset: 0x003F1F60
		// (remove) Token: 0x06005CA7 RID: 23719 RVA: 0x003F3D98 File Offset: 0x003F1F98
		public override event Action Stopped
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_2;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_2;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x06005CA8 RID: 23720 RVA: 0x001B61A1 File Offset: 0x001B43A1
		public override void Translate(Vector3 newPos)
		{
			this.EmitterPosition = newPos;
			this.transform_0.position = newPos;
		}

		// Token: 0x06005CA9 RID: 23721 RVA: 0x001B61B6 File Offset: 0x001B43B6
		public override void SetSpreadRange(Vector2 spreadRange)
		{
			this._spreadRange = spreadRange;
		}

		// Token: 0x06005CAA RID: 23722 RVA: 0x001B61BF File Offset: 0x001B43BF
		public override void UpdateSpread(float value)
		{
			value = Mathf.Clamp(value, this._spreadRange.x, this._spreadRange.y);
			this._soundPlayer.UpdateSpread(value);
		}

		// Token: 0x06005CAB RID: 23723 RVA: 0x001B61ED File Offset: 0x001B43ED
		public override void UpdateSpatialBlend(float value)
		{
			this._soundPlayer.UpdateSpatialBlend(value);
		}

		// Token: 0x06005CAC RID: 23724 RVA: 0x001B61FB File Offset: 0x001B43FB
		public override void ScaleMaxDistance(float value)
		{
			this._soundPlayer.ScaleMaxDistance(value);
		}

		// Token: 0x06005CAD RID: 23725 RVA: 0x001B6209 File Offset: 0x001B4409
		public override void FadeOut(float fadeOutSec)
		{
			this._soundPlayer.FadeOut(fadeOutSec);
		}

		// Token: 0x06005CAE RID: 23726 RVA: 0x001B6217 File Offset: 0x001B4417
		public override void FadeIn(float fadeInSec)
		{
			this._soundPlayer.FadeIn(fadeInSec);
		}

		// Token: 0x06005CAF RID: 23727 RVA: 0x001B6225 File Offset: 0x001B4425
		public override void OnDestroy()
		{
			if (this._soundPlayer != null)
			{
				this._soundPlayer.Played -= this.method_0;
				this._soundPlayer.Stopped -= this.action_2;
			}
			base.OnDestroy();
		}

		// Token: 0x040051EE RID: 20974
		[SerializeField]
		private BaseAmbientSoundPlayer _soundPlayer;

		// Token: 0x040051EF RID: 20975
		[SerializeField]
		private Vector2 _spreadRange = new Vector2(0f, 1f);

		// Token: 0x040051F0 RID: 20976
		private Transform transform_0;

		// Token: 0x040051F1 RID: 20977
		[CompilerGenerated]
		private Vector3 vector3_0;

		// Token: 0x040051F2 RID: 20978
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x040051F3 RID: 20979
		[CompilerGenerated]
		private Action action_1;

		// Token: 0x040051F4 RID: 20980
		[CompilerGenerated]
		private Action action_2;
	}
}
