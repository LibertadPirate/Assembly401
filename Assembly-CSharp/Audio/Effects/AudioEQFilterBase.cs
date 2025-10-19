using System;
using UnityEngine;

namespace Audio.Effects
{
	// Token: 0x02000A73 RID: 2675
	public abstract class AudioEQFilterBase : MonoBehaviour, GInterface84, GInterface69
	{
		// Token: 0x060055F3 RID: 22003 RVA: 0x003DDBE8 File Offset: 0x003DBDE8
		public void Init()
		{
			this.InitializeComponents();
			this._targetHpfQ = (this._currentHpfQ = this.shelfFilterQ);
			this._targetLpfQ = (this._currentLpfQ = this.shelfFilterQ);
			this.method_0();
			this._isInitialized = true;
		}

		// Token: 0x060055F4 RID: 22004 RVA: 0x003DDC34 File Offset: 0x003DBE34
		public void SetTargetLowPassSettings(float targetFrequency, float targetQ, bool applyImmediately = false)
		{
			if (base.enabled && this._isInitialized)
			{
				this._targetLpf = targetFrequency;
				this._targetLpfQ = targetQ;
				if (applyImmediately)
				{
					this._currentLpf = this._targetLpf;
					this._currentLpfQ = this._targetLpfQ;
					this.ApplyLowPass(this._currentLpf, this._currentLpfQ);
				}
				return;
			}
		}

		// Token: 0x060055F5 RID: 22005 RVA: 0x003DDC90 File Offset: 0x003DBE90
		public void SetTargetHighPassSettings(float targetFrequency, float targetQ, bool applyImmediately = false)
		{
			if (base.enabled && this._isInitialized)
			{
				this._targetHpf = targetFrequency;
				this._targetHpfQ = targetQ;
				if (applyImmediately)
				{
					this._currentHpf = this._targetHpf;
					this._currentHpfQ = this._targetHpfQ;
					this.ApplyHighPass(this._currentHpf, this._currentHpfQ);
				}
				return;
			}
		}

		// Token: 0x060055F6 RID: 22006 RVA: 0x001B18D9 File Offset: 0x001AFAD9
		public void method_0()
		{
			if (this._highPassEnabled)
			{
				this.ApplyHighPass(this._currentHpf, this._currentHpfQ);
			}
			if (this._lowPassEnabled)
			{
				this.ApplyLowPass(this._currentLpf, this._currentLpfQ);
			}
		}

		// Token: 0x060055F7 RID: 22007 RVA: 0x003DDCEC File Offset: 0x003DBEEC
		public void ResetValues()
		{
			float currentHpf = 20f;
			float num = 20f;
			this._currentHpf = currentHpf;
			this._targetHpf = num;
			this._targetHpfQ = (this._currentHpfQ = this.shelfFilterQ);
			float currentLpf = 22000f;
			num = 22000f;
			this._currentLpf = currentLpf;
			this._targetLpf = num;
			this._targetLpfQ = (this._currentLpfQ = this.shelfFilterQ);
			this.method_0();
		}

		// Token: 0x060055F8 RID: 22008 RVA: 0x001B190F File Offset: 0x001AFB0F
		public void SetActiveHighPass(bool active)
		{
			this._highPassEnabled = active;
			this.OnHighPassEnabled(active);
		}

		// Token: 0x060055F9 RID: 22009 RVA: 0x001B191F File Offset: 0x001AFB1F
		public void SetActiveLowPass(bool active)
		{
			this._lowPassEnabled = active;
			this.OnLowPassEnabled(active);
		}

		// Token: 0x060055FA RID: 22010 RVA: 0x001B192F File Offset: 0x001AFB2F
		public void SetActive(bool active)
		{
			this.OnSetActive(active);
		}

		// Token: 0x060055FB RID: 22011 RVA: 0x003DDD5C File Offset: 0x003DBF5C
		public void ManualUpdate()
		{
			if (base.enabled && this._isInitialized)
			{
				float deltaTime = Time.deltaTime;
				bool flag = false;
				if (!Mathf.Approximately(this._currentHpf, this._targetHpf))
				{
					this._currentHpf = Mathf.Lerp(this._currentHpf, this._targetHpf, deltaTime * this.lerpSpeed);
					flag = true;
				}
				if (!Mathf.Approximately(this._currentHpfQ, this._targetHpfQ))
				{
					this._currentHpfQ = Mathf.Lerp(this._currentHpfQ, this._targetHpfQ, deltaTime * this.lerpSpeed);
					flag = true;
				}
				if (!Mathf.Approximately(this._currentLpf, this._targetLpf))
				{
					this._currentLpf = Mathf.Lerp(this._currentLpf, this._targetLpf, deltaTime * this.lerpSpeed);
					flag = true;
				}
				if (!Mathf.Approximately(this._currentLpfQ, this._targetLpfQ))
				{
					this._currentLpfQ = Mathf.Lerp(this._currentLpfQ, this._targetLpfQ, deltaTime * this.lerpSpeed);
					flag = true;
				}
				if (flag)
				{
					this.method_0();
				}
				this.OnUpdate();
				return;
			}
		}

		// Token: 0x060055FC RID: 22012 RVA: 0x001B1938 File Offset: 0x001AFB38
		public virtual void OnUpdate()
		{
		}

		// Token: 0x060055FD RID: 22013
		public abstract void InitializeComponents();

		// Token: 0x060055FE RID: 22014
		public abstract void ApplyHighPass(float frequency, float q);

		// Token: 0x060055FF RID: 22015
		public abstract void ApplyLowPass(float frequency, float q);

		// Token: 0x06005600 RID: 22016
		public abstract void OnHighPassEnabled(bool targetState);

		// Token: 0x06005601 RID: 22017
		public abstract void OnLowPassEnabled(bool targetState);

		// Token: 0x06005602 RID: 22018
		public abstract void OnSetActive(bool active);

		// Token: 0x06005603 RID: 22019 RVA: 0x001B193A File Offset: 0x001AFB3A
		public AudioEQFilterBase()
		{
		}

		// Token: 0x04004BA8 RID: 19368
		[SerializeField]
		protected float lerpSpeed = 5f;

		// Token: 0x04004BA9 RID: 19369
		[SerializeField]
		protected float shelfFilterQ = 0.707f;

		// Token: 0x04004BAA RID: 19370
		protected float _targetHpf;

		// Token: 0x04004BAB RID: 19371
		protected float _targetLpf;

		// Token: 0x04004BAC RID: 19372
		protected float _targetHpfQ;

		// Token: 0x04004BAD RID: 19373
		protected float _targetLpfQ;

		// Token: 0x04004BAE RID: 19374
		protected float _currentHpf;

		// Token: 0x04004BAF RID: 19375
		protected float _currentLpf;

		// Token: 0x04004BB0 RID: 19376
		protected float _currentHpfQ;

		// Token: 0x04004BB1 RID: 19377
		protected float _currentLpfQ;

		// Token: 0x04004BB2 RID: 19378
		protected bool _isInitialized;

		// Token: 0x04004BB3 RID: 19379
		protected bool _highPassEnabled = true;

		// Token: 0x04004BB4 RID: 19380
		protected bool _lowPassEnabled = true;
	}
}
