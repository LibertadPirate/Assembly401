using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

namespace Audio.SpatialSystem
{
	// Token: 0x02000A79 RID: 2681
	public abstract class AudioFilter : MonoBehaviour, GInterface69
	{
		// Token: 0x17000C68 RID: 3176
		// (get) Token: 0x0600561C RID: 22044 RVA: 0x001B1A54 File Offset: 0x001AFC54
		// (set) Token: 0x0600561D RID: 22045 RVA: 0x001B1A5C File Offset: 0x001AFC5C
		public float FilterLevel { get; set; }

		// Token: 0x0600561E RID: 22046
		public abstract void ResetFilter();

		// Token: 0x0600561F RID: 22047
		public abstract void SetFilterParams(float value, bool applyImmediately = false, ESoundOcclusionType occlusionType = ESoundOcclusionType.FullOcclusion);

		// Token: 0x06005620 RID: 22048
		public abstract void SetResonance(float value);

		// Token: 0x06005621 RID: 22049
		public abstract void CalculateFrequency(float dt);

		// Token: 0x17000C69 RID: 3177
		// (get) Token: 0x06005622 RID: 22050 RVA: 0x001B1A65 File Offset: 0x001AFC65
		// (set) Token: 0x06005623 RID: 22051 RVA: 0x001B1A6D File Offset: 0x001AFC6D
		public bool Initialized { get; set; }

		// Token: 0x06005624 RID: 22052 RVA: 0x001B1A76 File Offset: 0x001AFC76
		public virtual void ManualUpdate()
		{
			if (this._isActive && base.enabled)
			{
				this.CalculateFrequency(Time.deltaTime);
				return;
			}
		}

		// Token: 0x06005625 RID: 22053 RVA: 0x001B1A94 File Offset: 0x001AFC94
		public void Awake()
		{
			this.OnAwake();
			this.ResetFilter();
			this.Initialized = true;
		}

		// Token: 0x06005626 RID: 22054 RVA: 0x001B1AA9 File Offset: 0x001AFCA9
		public virtual void SetActive(bool active)
		{
			if (this._isActive == active)
			{
				return;
			}
			this._isActive = active;
			if (this._isActive)
			{
				this.Enable();
				return;
			}
			this.Disable();
		}

		// Token: 0x06005627 RID: 22055 RVA: 0x001B1AD1 File Offset: 0x001AFCD1
		public virtual void OnAwake()
		{
		}

		// Token: 0x06005628 RID: 22056 RVA: 0x001B1AD3 File Offset: 0x001AFCD3
		public virtual void Enable()
		{
			this.Subscribe();
		}

		// Token: 0x06005629 RID: 22057 RVA: 0x003DE1EC File Offset: 0x003DC3EC
		public virtual void Subscribe()
		{
			StaticManager instance = StaticManager.Instance;
			if (instance != null)
			{
				instance.StaticUpdate += this.ManualUpdate;
			}
		}

		// Token: 0x0600562A RID: 22058 RVA: 0x003DE21C File Offset: 0x003DC41C
		public virtual void Unsubscribe()
		{
			StaticManager instance = StaticManager.Instance;
			if (instance != null)
			{
				instance.StaticUpdate -= this.ManualUpdate;
			}
		}

		// Token: 0x0600562B RID: 22059 RVA: 0x001B1ADB File Offset: 0x001AFCDB
		public virtual void Disable()
		{
			this.ResetFilter();
			this.Unsubscribe();
		}

		// Token: 0x0600562C RID: 22060 RVA: 0x001B1AE9 File Offset: 0x001AFCE9
		public virtual void OnDestroy()
		{
			this.ResetFilter();
			this.Unsubscribe();
		}

		// Token: 0x0600562D RID: 22061 RVA: 0x001B1AF7 File Offset: 0x001AFCF7
		public AudioFilter()
		{
		}

		// Token: 0x04004BC0 RID: 19392
		[CompilerGenerated]
		private float float_0;

		// Token: 0x04004BC1 RID: 19393
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x04004BC2 RID: 19394
		protected bool _isActive;
	}
}
