using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x0200078D RID: 1933
public class LightKeeperEyeTargetFollower : MonoBehaviour
{
	// Token: 0x170009FC RID: 2556
	// (get) Token: 0x06004014 RID: 16404 RVA: 0x001A255A File Offset: 0x001A075A
	public float LeftEyeUpBlendLastValue
	{
		get
		{
			return this.float_0;
		}
	}

	// Token: 0x170009FD RID: 2557
	// (get) Token: 0x06004015 RID: 16405 RVA: 0x001A2562 File Offset: 0x001A0762
	public string LefttEyeBlendOnUp
	{
		get
		{
			return this._leBlendOnUp;
		}
	}

	// Token: 0x170009FE RID: 2558
	// (get) Token: 0x06004016 RID: 16406 RVA: 0x001A256A File Offset: 0x001A076A
	public string RightEyeBlendOnUp
	{
		get
		{
			return this._reBlendOnUp;
		}
	}

	// Token: 0x170009FF RID: 2559
	// (get) Token: 0x06004017 RID: 16407 RVA: 0x001A2572 File Offset: 0x001A0772
	public float RightEyeUpBlendLastValue
	{
		get
		{
			return this.float_1;
		}
	}

	// Token: 0x17000A00 RID: 2560
	// (get) Token: 0x06004018 RID: 16408 RVA: 0x001A257A File Offset: 0x001A077A
	public Vector3 Vector3_0
	{
		get
		{
			return this._leftEye.up * -1f;
		}
	}

	// Token: 0x17000A01 RID: 2561
	// (get) Token: 0x06004019 RID: 16409 RVA: 0x001A2591 File Offset: 0x001A0791
	public Vector3 Vector3_1
	{
		get
		{
			return this._rightEye.up * -1f;
		}
	}

	// Token: 0x0600401A RID: 16410 RVA: 0x0036C694 File Offset: 0x0036A894
	public void Awake()
	{
		this.quaternion_0 = this._leftEye.rotation;
		this.quaternion_1 = this._rightEye.rotation;
		this.action_0 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3555>(new Action<GClass3555>(this.method_2));
		this.dictionary_0.Clear();
		for (int i = 0; i < this._headMesh.sharedMesh.blendShapeCount; i++)
		{
			int num = i;
			string blendShapeName = this._headMesh.sharedMesh.GetBlendShapeName(num);
			this.dictionary_0[blendShapeName] = num;
		}
	}

	// Token: 0x0600401B RID: 16411 RVA: 0x001A25A8 File Offset: 0x001A07A8
	public void OnDestroy()
	{
		Action action = this.action_0;
		if (action != null)
		{
			action();
		}
		this.action_0 = null;
		this.ToggleWorking(false);
	}

	// Token: 0x0600401C RID: 16412 RVA: 0x0036C728 File Offset: 0x0036A928
	public void method_0(GClass3555 invokedEvent)
	{
		GClass3555.EInteractState interactState = invokedEvent.InteractState;
		if (interactState == GClass3555.EInteractState.IsEntering)
		{
			this._transformToLookAt = invokedEvent.InteractingPlayer.CameraContainer.transform;
			this.ToggleWorking(true);
			return;
		}
		if (interactState != GClass3555.EInteractState.Exited)
		{
			return;
		}
		this.ToggleWorking(false);
	}

	// Token: 0x0600401D RID: 16413 RVA: 0x0036C76C File Offset: 0x0036A96C
	public void ToggleWorking(bool enable)
	{
		if (enable)
		{
			if (this.coroutine_0 == null)
			{
				this.vector3_0 = this._leftEye.up * -1f;
				this.vector3_3 = this._rightEye.up * -1f;
				this.vector3_1 = this._leftEye.position + this._leftEye.up * -1f - this._transformToLookAt.position;
				this.vector3_4 = this._rightEye.position + this._rightEye.up * -1f - this._transformToLookAt.position;
				this.vector3_2 = this.vector3_1;
				this.vector3_5 = this.vector3_4;
				this.coroutine_0 = base.StartCoroutine(this.method_1());
				return;
			}
		}
		else if (this.coroutine_0 != null)
		{
			base.StopCoroutine(this.coroutine_0);
			this.coroutine_0 = null;
			if (this._returnStartRotationOnEnd)
			{
				this._leftEye.rotation = this.quaternion_0;
				this._rightEye.rotation = this.quaternion_1;
			}
		}
	}

	// Token: 0x0600401E RID: 16414 RVA: 0x001A25C9 File Offset: 0x001A07C9
	public IEnumerator method_1()
	{
		LightKeeperEyeTargetFollower.Class559 @class = new LightKeeperEyeTargetFollower.Class559(0);
		@class.lightKeeperEyeTargetFollower_0 = this;
		return @class;
	}

	// Token: 0x0600401F RID: 16415 RVA: 0x001A25D8 File Offset: 0x001A07D8
	public void ToggleBlockBlendShapes(bool blockIt)
	{
		this.bool_0 = blockIt;
	}

	// Token: 0x06004020 RID: 16416 RVA: 0x001A25E1 File Offset: 0x001A07E1
	public float GetSignedAngle(float angle)
	{
		if (angle > 180f)
		{
			return angle - 360f;
		}
		return angle;
	}

	// Token: 0x06004021 RID: 16417 RVA: 0x001A25F4 File Offset: 0x001A07F4
	public void Update()
	{
		if (this._transformToLookAt != this.transform_0)
		{
			this.ToggleWorking(false);
			if (this._transformToLookAt != null)
			{
				this.ToggleWorking(true);
			}
			this.transform_0 = this._transformToLookAt;
		}
	}

	// Token: 0x06004023 RID: 16419 RVA: 0x001A2631 File Offset: 0x001A0831
	[CompilerGenerated]
	public void method_2(GClass3555 interactEvent)
	{
		this.method_0(interactEvent);
	}

	// Token: 0x04003434 RID: 13364
	[SerializeField]
	private Transform _transformToLookAt;

	// Token: 0x04003435 RID: 13365
	[SerializeField]
	private SkinnedMeshRenderer _headMesh;

	// Token: 0x04003436 RID: 13366
	[SerializeField]
	private float _lerpToTargetRotationSpeed;

	// Token: 0x04003437 RID: 13367
	[SerializeField]
	private float _angleDifForStartRotation;

	// Token: 0x04003438 RID: 13368
	[SerializeField]
	private float _angleDifForStopRotation = 1f;

	// Token: 0x04003439 RID: 13369
	[SerializeField]
	private bool _returnStartRotationOnEnd = true;

	// Token: 0x0400343A RID: 13370
	[SerializeField]
	private int angleToBlendShapeMultiplier = 10;

	// Token: 0x0400343B RID: 13371
	[SerializeField]
	private LightKeeperEyeTargetFollower.EEditorToggleEye _eyeToShow;

	// Token: 0x0400343C RID: 13372
	[SerializeField]
	private Transform _leftEye;

	// Token: 0x0400343D RID: 13373
	[SerializeField]
	private string _leBlendOnRight;

	// Token: 0x0400343E RID: 13374
	[SerializeField]
	private string _leBlendOnLeft;

	// Token: 0x0400343F RID: 13375
	[SerializeField]
	private string _leBlendOnUp;

	// Token: 0x04003440 RID: 13376
	[SerializeField]
	private string _leBlendOnDown;

	// Token: 0x04003441 RID: 13377
	[SerializeField]
	private Vector3 _leAdditionalRotation = new Vector3(-90f, 0f, 0f);

	// Token: 0x04003442 RID: 13378
	[SerializeField]
	private Space _leAdditionalRotSpace = Space.Self;

	// Token: 0x04003443 RID: 13379
	private Vector3 vector3_0;

	// Token: 0x04003444 RID: 13380
	private Quaternion quaternion_0;

	// Token: 0x04003445 RID: 13381
	private Vector3 vector3_1;

	// Token: 0x04003446 RID: 13382
	private Vector3 vector3_2;

	// Token: 0x04003447 RID: 13383
	private float float_0;

	// Token: 0x04003448 RID: 13384
	[SerializeField]
	private Transform _rightEye;

	// Token: 0x04003449 RID: 13385
	[SerializeField]
	private string _reBlendOnRight;

	// Token: 0x0400344A RID: 13386
	[SerializeField]
	private string _reBlendOnLeft;

	// Token: 0x0400344B RID: 13387
	[SerializeField]
	private string _reBlendOnUp;

	// Token: 0x0400344C RID: 13388
	[SerializeField]
	private string _reBlendOnDown;

	// Token: 0x0400344D RID: 13389
	[SerializeField]
	private Vector3 _reAdditionalRotation = new Vector3(-90f, 0f, 0f);

	// Token: 0x0400344E RID: 13390
	[SerializeField]
	private Space _reAdditionalRotSpace = Space.Self;

	// Token: 0x0400344F RID: 13391
	private Vector3 vector3_3;

	// Token: 0x04003450 RID: 13392
	private Quaternion quaternion_1;

	// Token: 0x04003451 RID: 13393
	private Vector3 vector3_4;

	// Token: 0x04003452 RID: 13394
	private Vector3 vector3_5;

	// Token: 0x04003453 RID: 13395
	private float float_1;

	// Token: 0x04003454 RID: 13396
	private Dictionary<string, int> dictionary_0 = new Dictionary<string, int>();

	// Token: 0x04003455 RID: 13397
	private Action action_0;

	// Token: 0x04003456 RID: 13398
	private Coroutine coroutine_0;

	// Token: 0x04003457 RID: 13399
	private bool bool_0 = true;

	// Token: 0x04003458 RID: 13400
	private Transform transform_0;

	// Token: 0x020024C1 RID: 9409
	public enum EEditorToggleEye
	{
		// Token: 0x0400D960 RID: 55648
		Left,
		// Token: 0x0400D961 RID: 55649
		Right
	}
}
