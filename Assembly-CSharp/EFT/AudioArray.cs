using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001234 RID: 4660
	public class AudioArray : MonoBehaviour
	{
		// Token: 0x1400022D RID: 557
		// (add) Token: 0x06009312 RID: 37650 RVA: 0x004B69CC File Offset: 0x004B4BCC
		// (remove) Token: 0x06009313 RID: 37651 RVA: 0x004B6A04 File Offset: 0x004B4C04
		public event Action<bool> Event_0
		{
			[CompilerGenerated]
			add
			{
				Action<bool> action = this.action_0;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<bool> action = this.action_0;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x06009314 RID: 37652 RVA: 0x004B6A3C File Offset: 0x004B4C3C
		public void Awake()
		{
			this.Init(null);
		}

		// Token: 0x06009315 RID: 37653 RVA: 0x001DA7DB File Offset: 0x001D89DB
		public void OnDisable()
		{
			Action<bool> action = this.action_0;
			if (action != null)
			{
				action(true);
			}
			Action<bool> action2 = this.action_0;
			if (action2 == null)
			{
				return;
			}
			action2(false);
		}

		// Token: 0x06009316 RID: 37654 RVA: 0x001DA800 File Offset: 0x001D8A00
		public void OnDestroy()
		{
			Action<bool> action = this.action_0;
			if (action != null)
			{
				action(true);
			}
			Action<bool> action2 = this.action_0;
			if (action2 == null)
			{
				return;
			}
			action2(false);
		}

		// Token: 0x06009317 RID: 37655 RVA: 0x001DA825 File Offset: 0x001D8A25
		public void Init(float? overlap = null)
		{
			if (this.list_0.Count == 0)
			{
				this.list_0 = base.gameObject.GetComponentsInChildren<AudioSource>().Where(new Func<AudioSource, bool>(this.method_2)).ToList<AudioSource>();
			}
		}

		// Token: 0x06009318 RID: 37656 RVA: 0x004B6A58 File Offset: 0x004B4C58
		public void PlaySequence(AudioSequence sequence, EAudioSequenceType sequenceType, bool volumetric, Action onCancel = null)
		{
			AudioArray.Struct463 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.audioArray_0 = this;
			@struct.sequence = sequence;
			@struct.sequenceType = sequenceType;
			@struct.volumetric = volumetric;
			@struct.onCancel = onCancel;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<AudioArray.Struct463>(ref @struct);
		}

		// Token: 0x06009319 RID: 37657 RVA: 0x004B6AB0 File Offset: 0x004B4CB0
		public void PlayWithOffset(AudioClip sound, bool volumetric, float offset, Action onFinish = null, Action onCancel = null)
		{
			AudioArray.Struct464 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.audioArray_0 = this;
			@struct.sound = sound;
			@struct.volumetric = volumetric;
			@struct.offset = offset;
			@struct.onFinish = onFinish;
			@struct.onCancel = onCancel;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<AudioArray.Struct464>(ref @struct);
		}

		// Token: 0x0600931A RID: 37658 RVA: 0x004B6B14 File Offset: 0x004B4D14
		public void PlayOneShot(AudioClip sound, bool volumetric, Action onFinish = null)
		{
			AudioArray.Struct461 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.audioArray_0 = this;
			@struct.sound = sound;
			@struct.volumetric = volumetric;
			@struct.onFinish = onFinish;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<AudioArray.Struct461>(ref @struct);
		}

		// Token: 0x0600931B RID: 37659 RVA: 0x004B6B64 File Offset: 0x004B4D64
		public Task PlayOneShotAsync(AudioClip sound, bool volumetric, Action onFinish = null)
		{
			AudioArray.Struct462 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.audioArray_0 = this;
			@struct.sound = sound;
			@struct.volumetric = volumetric;
			@struct.onFinish = onFinish;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<AudioArray.Struct462>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600931C RID: 37660 RVA: 0x004B6BC0 File Offset: 0x004B4DC0
		public void PlayLoop(AudioClip sound, bool volumetric)
		{
			this.Stop(volumetric);
			if (sound == null)
			{
				return;
			}
			List<AudioSource> list = this.method_1(volumetric);
			if (list.Count == 0)
			{
				return;
			}
			foreach (AudioSource audioSource in list)
			{
				audioSource.clip = sound;
				audioSource.loop = true;
				audioSource.Play();
			}
		}

		// Token: 0x0600931D RID: 37661 RVA: 0x004B6C3C File Offset: 0x004B4E3C
		public void method_0(bool isVolumetric, Action onCancelCallback, Action originalCallback = null)
		{
			AudioArray.Class1529 @class = new AudioArray.Class1529();
			@class.isVolumetric = isVolumetric;
			@class.audioArray_0 = this;
			@class.onCancelCallback = onCancelCallback;
			@class.originalCallback = originalCallback;
			this.Event_0 += @class.method_0;
		}

		// Token: 0x0600931E RID: 37662 RVA: 0x004B6C80 File Offset: 0x004B4E80
		public void Stop(bool volumetric)
		{
			Action<bool> action = this.action_0;
			if (action != null)
			{
				action(volumetric);
			}
			foreach (AudioSource audioSource in this.method_1(volumetric))
			{
				audioSource.Stop();
			}
		}

		// Token: 0x0600931F RID: 37663 RVA: 0x001DA85B File Offset: 0x001D8A5B
		public List<AudioSource> method_1(bool volumetric)
		{
			if (volumetric)
			{
				return this.list_0;
			}
			if (this._audioSource2D != null)
			{
				return new List<AudioSource>
				{
					this._audioSource2D
				};
			}
			return new List<AudioSource>();
		}

		// Token: 0x06009321 RID: 37665 RVA: 0x001DA89F File Offset: 0x001D8A9F
		[CompilerGenerated]
		public bool method_2(AudioSource source)
		{
			return source != this._audioSource2D;
		}

		// Token: 0x04007A80 RID: 31360
		[SerializeField]
		private AudioSource _audioSource2D;

		// Token: 0x04007A81 RID: 31361
		private List<AudioSource> list_0 = new List<AudioSource>();

		// Token: 0x04007A82 RID: 31362
		[CompilerGenerated]
		private Action<bool> action_0;

		// Token: 0x02002B27 RID: 11047
		[CompilerGenerated]
		public class Class1528
		{
			// Token: 0x06012BEE RID: 76782 RVA: 0x00243E3A File Offset: 0x0024203A
			public void method_0()
			{
				this.cancelled = true;
			}

			// Token: 0x0400F4F5 RID: 62709
			public bool cancelled;
		}

		// Token: 0x02002B28 RID: 11048
		[CompilerGenerated]
		public class Class1529
		{
			// Token: 0x06012BF0 RID: 76784 RVA: 0x0069F528 File Offset: 0x0069D728
			public void method_0(bool volumetric)
			{
				if (this.isVolumetric != volumetric)
				{
					return;
				}
				this.audioArray_0.Event_0 -= this.method_0;
				Action action = this.onCancelCallback;
				if (action != null)
				{
					action();
				}
				Action action2 = this.originalCallback;
				if (action2 == null)
				{
					return;
				}
				action2();
			}

			// Token: 0x0400F4F6 RID: 62710
			public bool isVolumetric;

			// Token: 0x0400F4F7 RID: 62711
			public AudioArray audioArray_0;

			// Token: 0x0400F4F8 RID: 62712
			public Action onCancelCallback;

			// Token: 0x0400F4F9 RID: 62713
			public Action originalCallback;
		}

		// Token: 0x02002B29 RID: 11049
		[CompilerGenerated]
		public class Class1530
		{
			// Token: 0x06012BF2 RID: 76786 RVA: 0x0069F578 File Offset: 0x0069D778
			public void method_0(float time, bool init = false)
			{
				foreach (AudioSource audioSource in this.sources)
				{
					if (init)
					{
						audioSource.DOKill(false);
					}
					if (audioSource == null)
					{
						break;
					}
					if (init && audioSource.clip != this.sequenceClip)
					{
						audioSource.loop = false;
						audioSource.clip = this.sequenceClip;
					}
					audioSource.time = time;
					if (init)
					{
						audioSource.Play();
					}
				}
			}

			// Token: 0x06012BF3 RID: 76787 RVA: 0x00243E53 File Offset: 0x00242053
			public void method_1()
			{
				this.cancelled = true;
			}

			// Token: 0x0400F4FA RID: 62714
			public List<AudioSource> sources;

			// Token: 0x0400F4FB RID: 62715
			public AudioClip sequenceClip;

			// Token: 0x0400F4FC RID: 62716
			public bool cancelled;
		}
	}
}
