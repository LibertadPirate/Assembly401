using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

// Token: 0x020005C0 RID: 1472
[ExecuteInEditMode]
public class DoorHandle : MonoBehaviour
{
	// Token: 0x0600302A RID: 12330 RVA: 0x00332E10 File Offset: 0x00331010
	[ContextMenu("Open Position")]
	public void OpenPos()
	{
		base.transform.localRotation = Quaternion.Slerp(this.DefaultRotation, this.OpenRotation, 1f);
		if (this.pos)
		{
			base.transform.localPosition = Vector3.Lerp(this.DefaultPosition, this.OpenPosition, 1f);
		}
	}

	// Token: 0x0600302B RID: 12331 RVA: 0x00332E68 File Offset: 0x00331068
	[ContextMenu("Default Position")]
	public void DefPos()
	{
		base.transform.localRotation = Quaternion.Slerp(this.OpenRotation, this.DefaultRotation, 1f);
		if (this.pos)
		{
			base.transform.localPosition = Vector3.Lerp(this.OpenPosition, this.DefaultPosition, 1f);
		}
	}

	// Token: 0x14000096 RID: 150
	// (add) Token: 0x0600302C RID: 12332 RVA: 0x00332EC0 File Offset: 0x003310C0
	// (remove) Token: 0x0600302D RID: 12333 RVA: 0x00332EF8 File Offset: 0x003310F8
	public event Action<BetterSource, Vector3> OnPlaySound
	{
		[CompilerGenerated]
		add
		{
			Action<BetterSource, Vector3> action = this.action_0;
			Action<BetterSource, Vector3> action2;
			do
			{
				action2 = action;
				Action<BetterSource, Vector3> value2 = (Action<BetterSource, Vector3>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<BetterSource, Vector3>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BetterSource, Vector3> action = this.action_0;
			Action<BetterSource, Vector3> action2;
			do
			{
				action2 = action;
				Action<BetterSource, Vector3> value2 = (Action<BetterSource, Vector3>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<BetterSource, Vector3>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600302E RID: 12334 RVA: 0x00196899 File Offset: 0x00194A99
	public void Awake()
	{
		if (this.pos)
		{
			base.transform.localPosition = this.DefaultPosition;
			base.transform.localRotation = this.DefaultRotation;
		}
	}

	// Token: 0x0600302F RID: 12335 RVA: 0x001968C5 File Offset: 0x00194AC5
	public void Open()
	{
		base.StartCoroutine(this.OpenCoroutine());
	}

	// Token: 0x06003030 RID: 12336 RVA: 0x001968D4 File Offset: 0x00194AD4
	public IEnumerator OpenCoroutine()
	{
		if (this.DownSound != null && this.DownSound.Length != 0)
		{
			AudioClip audioClip = this.DownSound[UnityEngine.Random.Range(0, this.DownSound.Length)];
			if (audioClip == null)
			{
				Debug.LogError(string.Format("DoorHandle {0} has empty array of sounds", base.transform.parent));
			}
			else
			{
				BetterSource betterSource = MonoBehaviourSingleton<BetterAudio>.Instance.PlayAtPoint(base.transform.position, audioClip, CameraClass.Instance.Distance(base.transform.position), BetterAudio.AudioSourceGroupType.Environment, 14, 0.8f, EOcclusionTest.None, null, false);
				if (betterSource != null)
				{
					Action<BetterSource, Vector3> action = this.action_0;
					if (action != null)
					{
						action(betterSource, base.transform.position);
					}
				}
			}
		}
		bool flag = false;
		if (this.OpenAnimation != null && this.OpenAnimation.length != 0)
		{
			float num = 0f;
			do
			{
				num += Time.deltaTime;
				float t = this.OpenAnimation.Evaluate(num);
				base.transform.localRotation = Quaternion.Slerp(this.DefaultRotation, this.OpenRotation, t);
				if (this.pos)
				{
					base.transform.localPosition = Vector3.Lerp(this.DefaultPosition, this.OpenPosition, t);
				}
				if (this.UpSound.Length != 0 && !flag && num > this.OpenAnimation[this.OpenAnimation.length - 1].time / 2f)
				{
					AudioClip audioClip2 = this.UpSound[UnityEngine.Random.Range(0, this.UpSound.Length)];
					if (audioClip2 == null)
					{
						Debug.LogError(string.Format("DoorHandle {0} has empty array of sounds", base.transform.parent));
					}
					else
					{
						BetterSource betterSource2 = MonoBehaviourSingleton<BetterAudio>.Instance.PlayAtPoint(base.transform.position, audioClip2, CameraClass.Instance.Distance(base.transform.position), BetterAudio.AudioSourceGroupType.InteractiveObjects, 14, 0.8f, EOcclusionTest.None, null, false);
						if (betterSource2 != null)
						{
							Action<BetterSource, Vector3> action2 = this.action_0;
							if (action2 != null)
							{
								action2(betterSource2, base.transform.position);
							}
						}
					}
					flag = true;
				}
				yield return null;
			}
			while (num < this.OpenAnimation[this.OpenAnimation.length - 1].time);
			yield break;
		}
		Debug.LogErrorFormat(this, "Door handle doesn't have any open animation:" + base.transform.GetFullPath(true), Array.Empty<object>());
		yield break;
	}

	// Token: 0x0400260B RID: 9739
	private const int int_0 = 14;

	// Token: 0x0400260C RID: 9740
	public Quaternion OpenRotation;

	// Token: 0x0400260D RID: 9741
	public Quaternion DefaultRotation;

	// Token: 0x0400260E RID: 9742
	public AnimationCurve OpenAnimation;

	// Token: 0x0400260F RID: 9743
	public AnimationCurve LockedAnimation;

	// Token: 0x04002610 RID: 9744
	public bool pos;

	// Token: 0x04002611 RID: 9745
	public Vector3 OpenPosition;

	// Token: 0x04002612 RID: 9746
	public Vector3 DefaultPosition;

	// Token: 0x04002613 RID: 9747
	public AudioClip[] DownSound;

	// Token: 0x04002614 RID: 9748
	public AudioClip[] UpSound;

	// Token: 0x04002615 RID: 9749
	private float float_0;

	// Token: 0x04002616 RID: 9750
	[CompilerGenerated]
	private Action<BetterSource, Vector3> action_0;
}
