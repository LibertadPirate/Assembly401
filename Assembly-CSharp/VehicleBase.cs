using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BezierSplineTools;
using EFT;
using EFT.GlobalEvents;
using EFT.Vehicle;
using UnityEngine;

// Token: 0x020005B1 RID: 1457
public class VehicleBase : MonoBehaviour, GInterface25
{
	// Token: 0x170007FB RID: 2043
	// (get) Token: 0x06002F95 RID: 12181 RVA: 0x00196218 File Offset: 0x00194418
	// (set) Token: 0x06002F96 RID: 12182 RVA: 0x00196220 File Offset: 0x00194420
	public EBtrState BtrState { get; set; }

	// Token: 0x170007FC RID: 2044
	// (get) Token: 0x06002F97 RID: 12183 RVA: 0x00196229 File Offset: 0x00194429
	// (set) Token: 0x06002F98 RID: 12184 RVA: 0x00196231 File Offset: 0x00194431
	public EVehicleRouteState VehicleRouteState { get; set; }

	// Token: 0x170007FD RID: 2045
	// (get) Token: 0x06002F99 RID: 12185 RVA: 0x0019623A File Offset: 0x0019443A
	// (set) Token: 0x06002F9A RID: 12186 RVA: 0x00196242 File Offset: 0x00194442
	public bool IsPaid { get; set; }

	// Token: 0x170007FE RID: 2046
	// (get) Token: 0x06002F9B RID: 12187 RVA: 0x0019624B File Offset: 0x0019444B
	// (set) Token: 0x06002F9C RID: 12188 RVA: 0x00196253 File Offset: 0x00194453
	public PathConfig CurrentPathConfig
	{
		get
		{
			return this._currentPathConfig;
		}
		set
		{
			this._currentPathConfig = value;
		}
	}

	// Token: 0x170007FF RID: 2047
	// (get) Token: 0x06002F9D RID: 12189 RVA: 0x0019625C File Offset: 0x0019445C
	// (set) Token: 0x06002F9E RID: 12190 RVA: 0x00196264 File Offset: 0x00194464
	public MoveByPathType MoveByPathType { get; set; }

	// Token: 0x17000800 RID: 2048
	// (get) Token: 0x06002F9F RID: 12191 RVA: 0x0019626D File Offset: 0x0019446D
	// (set) Token: 0x06002FA0 RID: 12192 RVA: 0x00196275 File Offset: 0x00194475
	public EVehicleMoveDirection VehicleMoveDirection { get; set; }

	// Token: 0x06002FA1 RID: 12193 RVA: 0x0019627E File Offset: 0x0019447E
	public virtual void Start()
	{
		this.VehicleRouteState = EVehicleRouteState.OnDepot;
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002FA2 RID: 12194 RVA: 0x00196293 File Offset: 0x00194493
	public virtual void Update()
	{
	}

	// Token: 0x06002FA3 RID: 12195 RVA: 0x003305BC File Offset: 0x0032E7BC
	public void FixedUpdate()
	{
		this.float_10 = this.moveSpeed * Time.fixedDeltaTime;
		this.previousCurrentSpeed = this.currentSpeed;
		this.PauseProcess();
		this.MoveProcess();
		this.method_24(Time.fixedDeltaTime);
		if (this.bool_8)
		{
			this.method_20();
		}
		this.vector3_0 = base.transform.position;
	}

	// Token: 0x06002FA4 RID: 12196 RVA: 0x00196295 File Offset: 0x00194495
	public virtual bool IsDoorsClosed()
	{
		return false;
	}

	// Token: 0x06002FA5 RID: 12197 RVA: 0x00196298 File Offset: 0x00194498
	public virtual void HitFromPlayer(Player player)
	{
	}

	// Token: 0x06002FA6 RID: 12198 RVA: 0x00330620 File Offset: 0x0032E820
	public void Initialization(MapPathConfig mapPathsConfig)
	{
		this.MapPathConfig = mapPathsConfig;
		this.float_7 = 0.1f;
		this.float_6 = 0.1f;
		this.dictionary_0 = this.MapPathConfig.GetPathParts(this._currentPathConfig.GetAllPathPoints());
		this.turnCheckerObject.transform.parent = null;
	}

	// Token: 0x06002FA7 RID: 12199 RVA: 0x00330678 File Offset: 0x0032E878
	public void SpawnInEnterPoint()
	{
		PathPartBase pathPartBase = this.dictionary_0[this._currentPathConfig.enterPoint];
		base.transform.position = pathPartBase.transform.position;
		base.transform.rotation = pathPartBase.transform.rotation;
		this.pathDestination_1 = (pathPartBase as PathDestination);
		this.pathDestination_0 = this.pathDestination_1;
		this.float_7 = 0.1f;
		GlobalEventHandlerClass.CreateEvent<BtrSpawnOnThePathEvent>().Invoke(pathPartBase.transform.position, pathPartBase.transform.rotation, string.Empty);
	}

	// Token: 0x06002FA8 RID: 12200 RVA: 0x00330710 File Offset: 0x0032E910
	public void SpawnInPoint(int index)
	{
		string key = this._currentPathConfig.pathPoints[index];
		PathPartBase pathPartBase = this.dictionary_0[key];
		base.transform.position = pathPartBase.transform.position;
		this.pathDestination_1 = (pathPartBase as PathDestination);
		this.pathDestination_0 = this.pathDestination_1;
	}

	// Token: 0x06002FA9 RID: 12201 RVA: 0x0019629A File Offset: 0x0019449A
	public void MoveEnable()
	{
		this.Reset();
		base.gameObject.SetActive(true);
		this.SpawnInEnterPoint();
		this.bool_1 = true;
		this.method_12();
		this.VehicleRouteState = EVehicleRouteState.OnRoute;
		base.StartCoroutine(this.method_0(true));
	}

	// Token: 0x06002FAA RID: 12202 RVA: 0x001962D6 File Offset: 0x001944D6
	public void MoveDisable()
	{
		this.Reset();
		this.VehicleRouteState = EVehicleRouteState.OnDepot;
	}

	// Token: 0x06002FAB RID: 12203 RVA: 0x0033076C File Offset: 0x0032E96C
	public void MoveToDestination(string destinationID)
	{
		PathSpline pathSplineByPoints = this.MapPathConfig.GetPathSplineByPoints(this.pathDestination_1.id, destinationID);
		this.method_2();
		this.method_17(pathSplineByPoints);
		this.BtrState = (this.IsPaid ? EBtrState.StopPaid : EBtrState.Stop);
		PathDestination exists = this.MapPathConfig.GetPartPathByID(destinationID) as PathDestination;
		if (exists)
		{
			this.pathDestination_0 = exists;
		}
		this.bool_3 = true;
		this.bool_5 = false;
		this.method_4();
	}

	// Token: 0x06002FAC RID: 12204 RVA: 0x001962E5 File Offset: 0x001944E5
	public IEnumerator method_0(bool state)
	{
		VehicleBase.Class358 @class = new VehicleBase.Class358(0);
		@class.vehicleBase_0 = this;
		@class.state = state;
		return @class;
	}

	// Token: 0x06002FAD RID: 12205 RVA: 0x003307E8 File Offset: 0x0032E9E8
	public void MovePauseOn(float pauseDuration)
	{
		if (pauseDuration != 0f)
		{
			this.float_15 = 0f;
			this.float_14 = pauseDuration;
			this.bool_9 = true;
			this.timeToEndPause = this.float_14 - this.float_15;
			this.BtrState = (this.IsPaid ? EBtrState.StopPaid : EBtrState.Stop);
			GlobalEventHandlerClass.CreateEvent<BtrPauseMoveEvent>().Invoke(this.bool_9);
		}
		else
		{
			this.MovePauseOff();
		}
		this.method_22();
	}

	// Token: 0x06002FAE RID: 12206 RVA: 0x0033085C File Offset: 0x0032EA5C
	public void MovePauseOff()
	{
		if (!this.IsPaid)
		{
			this.ExtractPassengers();
		}
		this.BtrState = EBtrState.Running;
		this.float_15 = 0f;
		this.float_14 = 0f;
		this.bool_9 = false;
		this.bool_4 = false;
		this.bool_6 = true;
		if (this.bool_5)
		{
			this.method_12();
		}
		this.CheckNeedReverse(this.pathDestination_1, this.pathSpline_0);
		GlobalEventHandlerClass.CreateEvent<BtrPauseMoveEvent>().Invoke(this.bool_9);
	}

	// Token: 0x06002FAF RID: 12207 RVA: 0x001962FB File Offset: 0x001944FB
	public void method_1()
	{
		this.method_17(this.pathSpline_1);
		this.bool_3 = true;
	}

	// Token: 0x06002FB0 RID: 12208 RVA: 0x00196310 File Offset: 0x00194510
	public virtual void ExtractPassengers()
	{
	}

	// Token: 0x06002FB1 RID: 12209 RVA: 0x00196312 File Offset: 0x00194512
	public void MoveProcess()
	{
		if (!this.bool_9 && this.bool_3 && this.pathSpline_0 != null)
		{
			this.method_3();
			return;
		}
		this.currentSpeed = 0f;
	}

	// Token: 0x06002FB2 RID: 12210 RVA: 0x003308DC File Offset: 0x0032EADC
	public void PauseProcess()
	{
		if (this.bool_9)
		{
			this.float_15 += Time.fixedDeltaTime;
			this.timeToEndPause = this.float_14 - this.float_15;
			if (this.timeToEndPause < this.readyToDeparture && !this.bool_10)
			{
				this.bool_10 = true;
				GlobalEventHandlerClass.CreateEvent<BtrReadyToDepartureEvent>().Invoke();
			}
			else if (this.timeToEndPause > this.readyToDeparture)
			{
				this.bool_10 = false;
			}
			if (this.float_15 <= this.float_14)
			{
				return;
			}
			this.timeToEndPause = 0f;
			this.MovePauseOff();
		}
	}

	// Token: 0x06002FB3 RID: 12211 RVA: 0x00330978 File Offset: 0x0032EB78
	public void Reset()
	{
		this.BtrState = EBtrState.Stop;
		this.bool_5 = true;
		this.pathDestination_1 = null;
		this.pathSpline_0 = null;
		this.pathDestination_0 = null;
		this.bool_3 = false;
		this.bool_1 = false;
		this.bool_9 = false;
		this.bool_8 = false;
		this.float_4 = 0f;
		this.int_2 = 0;
		this.float_14 = 0f;
		this.float_15 = 0f;
		this.float_7 = 0.1f;
		this.float_6 = 0.1f;
		this.float_10 = this.moveSpeed / (float)Application.targetFrameRate;
		this.method_4();
		base.transform.position = this.MapPathConfig.DepotPosition;
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002FB4 RID: 12212 RVA: 0x00330A40 File Offset: 0x0032EC40
	public void method_2()
	{
		float num = this.float_14 - this.float_15;
		this.float_15 += num - this.readyToDeparture;
		this.timeToEndPause = this.float_14 - this.float_15;
	}

	// Token: 0x06002FB5 RID: 12213 RVA: 0x00330A84 File Offset: 0x0032EC84
	public void method_3()
	{
		this.VehicleMoveDirection = (this.method_21() ? EVehicleMoveDirection.Backward : EVehicleMoveDirection.Forward);
		if (this.float_13 < this.float_12)
		{
			this.float_13 += Time.fixedDeltaTime;
			return;
		}
		if (!this.IsDoorsClosed())
		{
			return;
		}
		PathSpline pathSpline = this.pathSpline_0;
		float num = this.method_11();
		float num2 = this.method_10();
		bool flag = num < this.turnCheckSensitivity;
		bool flag2 = num2 < this.endSplineDecelerationDistance && this.bool_6;
		if (flag && !flag2)
		{
			if (this.float_7 >= this.decreaseSpeedOnTurnLimit)
			{
				this.float_7 -= this.decelerationSpeed * Time.fixedDeltaTime;
				this.float_7 = Mathf.Clamp(this.float_7, this.decreaseSpeedOnTurnLimit, 1f);
				this.float_8 = 0f;
			}
		}
		else if ((flag2 && !flag) || (flag2 && flag))
		{
			Vector3 b = this.method_9();
			b.y = base.transform.position.y;
			if (this.float_8 == 0f)
			{
				this.float_8 = Vector3.Distance(base.transform.position, b);
			}
			float num3 = Vector3.Distance(base.transform.position, b);
			float num4 = this.float_8 / 100f;
			float value = num3 / num4 / 100f;
			this.float_7 = Mathf.Clamp(value, 0.05f, this.float_7);
		}
		else if (!flag2 && !flag)
		{
			this.float_7 += this.accelerationSpeed * Time.fixedDeltaTime;
			this.float_7 = Mathf.Clamp(this.float_7, 0.05f, 1f);
			this.float_8 = 0f;
		}
		Vector3 position = base.transform.position;
		Vector3 vector = default(Vector3);
		float num5 = this.bool_2 ? 1f : -1f;
		float num6 = this.float_4;
		for (int i = 0; i < this.int_4; i++)
		{
			num6 = this.float_4 + this.float_6 * this.float_7 * Time.fixedDeltaTime * num5;
			vector = pathSpline.spline.GetPointWithCurvesLengthCache(num6);
			vector.y = base.transform.position.y;
			position.y = base.transform.position.y;
			this.float_11 = Vector3.Distance(vector, position);
			if (this.float_11 < this.float_10 * this.float_7)
			{
				this.float_6 *= 1.1f;
			}
			else
			{
				this.float_6 *= 0.9f;
			}
			if (this.bool_2 ? (num6 > 1f) : (num6 < 0f))
			{
				this.method_6();
				return;
			}
		}
		vector.y = base.transform.position.y;
		float num7 = Vector3.Distance(base.transform.position, vector) / Time.fixedDeltaTime;
		if (this.bool_7)
		{
			float num8 = this.currentSpeed / num7;
			this.float_6 *= num8;
			for (int j = 0; j < this.int_4; j++)
			{
				num6 = this.float_4 + this.float_6 * this.float_7 * Time.fixedDeltaTime * num5;
				vector = pathSpline.spline.GetPointWithCurvesLengthCache(num6);
				vector.y = base.transform.position.y;
				position.y = base.transform.position.y;
				this.float_11 = Vector3.Distance(vector, position);
				if (this.float_11 < this.float_10 * this.float_7)
				{
					this.float_6 *= 1.1f;
				}
				else
				{
					this.float_6 *= 0.9f;
				}
			}
			vector = pathSpline.spline.GetPointWithCurvesLengthCache(num6);
			vector.y = base.transform.position.y;
			num7 = Vector3.Distance(base.transform.position, vector) / Time.fixedDeltaTime;
		}
		this.currentSpeed = this.method_5(num7);
		base.transform.position = vector;
		if (this.lookForward)
		{
			Quaternion rotation = base.transform.rotation;
			Vector3 worldPosition = default(Vector3);
			if (this.method_21())
			{
				worldPosition = vector - (vector - position).normalized;
			}
			else
			{
				worldPosition = vector + (vector - position).normalized;
			}
			base.transform.LookAt(worldPosition);
			float num9 = Quaternion.Angle(rotation, base.transform.rotation);
			if (num9 < 90f && num9 != 0f)
			{
				Quaternion rotation2 = base.transform.rotation;
				Quaternion rotation3 = Quaternion.Lerp(rotation, rotation2, this.horizontalRotateLerp);
				base.transform.rotation = rotation3;
			}
			else
			{
				base.transform.rotation = rotation;
			}
		}
		this.float_4 = num6;
		this.bool_7 = false;
	}

	// Token: 0x06002FB6 RID: 12214 RVA: 0x00196344 File Offset: 0x00194544
	public void method_4()
	{
		this.float_13 = 0f;
	}

	// Token: 0x06002FB7 RID: 12215 RVA: 0x00330FA0 File Offset: 0x0032F1A0
	public float method_5(float newSpeed)
	{
		this.int_0++;
		if ((float)this.int_0 == this.float_1)
		{
			this.method_22();
			this.int_0 = 1;
		}
		this.float_0 += newSpeed;
		return this.float_0 / (float)this.int_0;
	}

	// Token: 0x06002FB8 RID: 12216 RVA: 0x00330FF4 File Offset: 0x0032F1F4
	public void method_6()
	{
		this.float_4 = 0f;
		this.bool_2 = true;
		this.bool_3 = false;
		if (this.bool_6)
		{
			this.float_7 = 0.1f;
			this.float_6 = 0.1f;
		}
		if (!this.bool_4)
		{
			this.method_13(this.pathDestination_0);
			return;
		}
		this.method_7();
	}

	// Token: 0x06002FB9 RID: 12217 RVA: 0x00331054 File Offset: 0x0032F254
	public void method_7()
	{
		this.int_3++;
		if (this.int_3 < this.pathReverseData_0.reverseParts.Count)
		{
			if (this.int_3 == this.pathReverseData_0.reverseParts.Count - 1)
			{
				this.bool_6 = false;
			}
			this.pathReversePart_0 = this.pathReverseData_0.reverseParts[this.int_3];
			this.method_17(this.pathReversePart_0.spline);
			this.bool_3 = true;
			return;
		}
		this.method_8();
		this.method_3();
	}

	// Token: 0x06002FBA RID: 12218 RVA: 0x00196351 File Offset: 0x00194551
	public void method_8()
	{
		this.method_1();
		this.bool_4 = false;
		this.bool_7 = true;
		this.int_3 = 0;
		this.bool_6 = true;
	}

	// Token: 0x06002FBB RID: 12219 RVA: 0x003310EC File Offset: 0x0032F2EC
	public Vector3 method_9()
	{
		Vector3 result = base.transform.position;
		if (this.bool_2)
		{
			result = this.pathSpline_0.spline.GetPointWithCurvesLengthCache(1f);
		}
		else
		{
			result = this.pathSpline_0.spline.GetPointWithCurvesLengthCache(0f);
		}
		return result;
	}

	// Token: 0x06002FBC RID: 12220 RVA: 0x0033113C File Offset: 0x0032F33C
	public float method_10()
	{
		Vector3 b = base.transform.position;
		if (this.bool_2)
		{
			b = this.pathSpline_0.spline.GetPointWithCurvesLengthCache(1f);
		}
		else
		{
			b = this.pathSpline_0.spline.GetPointWithCurvesLengthCache(0f);
		}
		b.y = base.transform.position.y;
		return Vector3.Distance(base.transform.position, b);
	}

	// Token: 0x06002FBD RID: 12221 RVA: 0x003311B4 File Offset: 0x0032F3B4
	public float method_11()
	{
		float t = this.float_4;
		if (this.bool_2)
		{
			t = this.float_4 + this.checkTurnDistanceTime * this.float_6 * this.float_7 * Time.fixedDeltaTime;
		}
		else
		{
			t = this.float_4 - this.checkTurnDistanceTime * this.float_6 * this.float_7 * Time.fixedDeltaTime;
		}
		Vector3 pointWithCurvesLengthCache = this.pathSpline_0.spline.GetPointWithCurvesLengthCache(t);
		this.turnCheckerObject.transform.position = pointWithCurvesLengthCache;
		Vector3 position = base.transform.position;
		position.y = pointWithCurvesLengthCache.y;
		Vector3 lhs = Vector3.zero;
		if (this.method_21())
		{
			lhs = base.transform.forward * -1f;
		}
		else
		{
			lhs = base.transform.forward;
		}
		return Vector3.Dot(lhs, (pointWithCurvesLengthCache - position).normalized);
	}

	// Token: 0x06002FBE RID: 12222 RVA: 0x0033129C File Offset: 0x0032F49C
	public void method_12()
	{
		if (!this.bool_1)
		{
			return;
		}
		if (this._currentPathConfig.once)
		{
			int num = this.method_14(this.pathDestination_0) + 1;
			if (num >= this.dictionary_0.Count - 1)
			{
				this.bool_1 = false;
				return;
			}
			PathSpline pathSpline = this.dictionary_0.ElementAt(num).Value as PathSpline;
			PathDestination x = this.dictionary_0.ElementAt(num + 1).Value as PathDestination;
			if (x != null)
			{
				this.pathDestination_0 = x;
			}
			if (pathSpline != null)
			{
				this.method_17(pathSpline);
				this.bool_3 = true;
				this.method_4();
				this.BtrState = EBtrState.Running;
				return;
			}
		}
		else if (this._currentPathConfig.circle)
		{
			int num2 = this.method_14(this.pathDestination_0) + 1;
			if (num2 >= this.dictionary_0.Count - 1)
			{
				this.int_2++;
				this.MoveToDestination(this._currentPathConfig.pathPoints[0]);
				this.BtrState = EBtrState.Running;
				return;
			}
			if (this.int_2 >= this._currentPathConfig.circleCount)
			{
				this.bool_1 = false;
				this.MoveToDestination(this._currentPathConfig.exitPoint);
				this.BtrState = EBtrState.Running;
				return;
			}
			PathSpline pathSpline2 = this.dictionary_0.ElementAt(num2).Value as PathSpline;
			PathDestination x2 = this.dictionary_0.ElementAt(num2 + 1).Value as PathDestination;
			if (x2 != null)
			{
				this.pathDestination_0 = x2;
			}
			if (pathSpline2 != null)
			{
				this.method_17(pathSpline2);
				this.method_4();
				this.bool_3 = true;
				this.BtrState = EBtrState.Running;
			}
		}
	}

	// Token: 0x06002FBF RID: 12223 RVA: 0x0033145C File Offset: 0x0032F65C
	public void method_13(PathDestination pathDestination)
	{
		base.transform.position = pathDestination.transform.position;
		this.float_7 = 0.1f;
		this.float_6 = 0.1f;
		this.bool_5 = true;
		this.IsPaid = false;
		this.method_16(pathDestination);
		this.method_15();
		if (pathDestination.id == this._currentPathConfig.exitPoint)
		{
			GDelegate32 incomingToDestinationEvent = this.IncomingToDestinationEvent;
			if (incomingToDestinationEvent != null)
			{
				incomingToDestinationEvent(pathDestination, false, true, false);
			}
			this.MoveDisable();
		}
		else if (pathDestination.id == this._currentPathConfig.enterPoint)
		{
			GDelegate32 incomingToDestinationEvent2 = this.IncomingToDestinationEvent;
			if (incomingToDestinationEvent2 != null)
			{
				incomingToDestinationEvent2(pathDestination, true, false, false);
			}
		}
		else
		{
			bool isLastRotePoint = (this._currentPathConfig.circle && this.int_2 == this._currentPathConfig.circleCount && pathDestination.id == this._currentPathConfig.pathPoints[0]) | (this._currentPathConfig.once && pathDestination.id == this._currentPathConfig.pathPoints[this._currentPathConfig.pathPoints.Count - 1]);
			GDelegate32 incomingToDestinationEvent3 = this.IncomingToDestinationEvent;
			if (incomingToDestinationEvent3 != null)
			{
				incomingToDestinationEvent3(pathDestination, false, false, isLastRotePoint);
			}
		}
		this.OnIncomingToDestination(pathDestination.id);
	}

	// Token: 0x06002FC0 RID: 12224 RVA: 0x00196375 File Offset: 0x00194575
	public virtual void OnIncomingToDestination(string pathID)
	{
	}

	// Token: 0x06002FC1 RID: 12225 RVA: 0x00196377 File Offset: 0x00194577
	public int method_14(PathPartBase pathPart)
	{
		return this.dictionary_0.Values.ToList<PathPartBase>().IndexOf(pathPart);
	}

	// Token: 0x06002FC2 RID: 12226 RVA: 0x0019638F File Offset: 0x0019458F
	public void method_15()
	{
		this.float_14 = UnityEngine.Random.Range(this.pauseDurationRange.x, this.pauseDurationRange.y);
		this.MovePauseOn(this.float_14);
	}

	// Token: 0x06002FC3 RID: 12227 RVA: 0x001963BE File Offset: 0x001945BE
	public void method_16(PathDestination pathDestination)
	{
		this.pathSpline_0 = null;
		this.pathDestination_1 = pathDestination;
	}

	// Token: 0x06002FC4 RID: 12228 RVA: 0x003315BC File Offset: 0x0032F7BC
	public void method_17(PathSpline nextPathSpline)
	{
		this.pathSpline_0 = nextPathSpline;
		Vector3[] points = this.pathSpline_0.spline.Points;
		Vector3 position = points[points.Length - 1];
		Vector3 position2 = points[0];
		float num = Vector3.Distance(base.transform.position, this.pathSpline_0.transform.TransformPoint(position));
		float num2 = Vector3.Distance(base.transform.position, this.pathSpline_0.transform.TransformPoint(position2));
		bool needReverse = num < num2;
		this.method_19(needReverse);
		this.method_18(this.pathSpline_0.spline);
	}

	// Token: 0x06002FC5 RID: 12229 RVA: 0x001963CE File Offset: 0x001945CE
	public void method_18(BezierSpline spline)
	{
		spline.CreateCurvesLengthCache(0.01f);
		this.float_5 = spline.GetLengthFromChache();
	}

	// Token: 0x06002FC6 RID: 12230 RVA: 0x001963E7 File Offset: 0x001945E7
	public void method_19(bool needReverse)
	{
		if (needReverse)
		{
			this.float_4 = 1f;
			this.bool_2 = false;
			return;
		}
		this.float_4 = 0f;
		this.bool_2 = true;
	}

	// Token: 0x06002FC7 RID: 12231 RVA: 0x00331654 File Offset: 0x0032F854
	public void method_20()
	{
		Vector3 position = this.surfaceCheckerCenter.transform.position;
		Vector3 direction = this.surfaceCheckerCenter.transform.up * -1f;
		RaycastHit raycastHit = default(RaycastHit);
		if (Physics.Raycast(position, direction, out raycastHit, 30f, EFTHardSettings.Instance.MOVEMENT_MASK))
		{
			if (raycastHit.transform.CompareTag("Vehicle"))
			{
				base.transform.position = this.vector3_1;
				base.transform.forward = this.vector3_2;
				return;
			}
			if (Math.Abs(base.transform.position.y - raycastHit.point.y) > this.snappingThresholdDistance)
			{
				return;
			}
			base.transform.position = raycastHit.point;
			this.vector3_1 = raycastHit.point;
		}
		Vector3 position2 = this.SurfaceCheckerFront.transform.position;
		Vector3 direction2 = this.SurfaceCheckerFront.transform.up * -1f;
		RaycastHit raycastHit2 = default(RaycastHit);
		if (Physics.Raycast(position2, direction2, out raycastHit2, 30f, EFTHardSettings.Instance.MOVEMENT_MASK))
		{
			if (raycastHit2.transform.CompareTag("Vehicle"))
			{
				return;
			}
			if (Math.Abs(this.SurfaceCheckerFront.transform.position.y - raycastHit2.point.y) > this.snappingThresholdDistance)
			{
				return;
			}
			Vector3 forward = base.transform.forward;
			Vector3 worldPosition = default(Vector3);
			if (this.method_21())
			{
				worldPosition = raycastHit2.point - (raycastHit2.point - base.transform.position).normalized;
			}
			else
			{
				worldPosition = raycastHit2.point + (raycastHit2.point - base.transform.position).normalized;
			}
			base.transform.LookAt(worldPosition);
			Vector3 forward2 = base.transform.forward;
			Vector3 forward3 = Vector3.Lerp(forward, forward2, this.verticalRotateLerp);
			base.transform.forward = forward3;
			this.vector3_2 = forward3;
		}
	}

	// Token: 0x06002FC8 RID: 12232 RVA: 0x00331884 File Offset: 0x0032FA84
	public void CheckNeedReverse(PathDestination pathDestination, PathSpline spline)
	{
		if (this.pathDestination_1 == null || !this.pathDestination_1.useReverse)
		{
			return;
		}
		Vector3 forward = base.transform.forward;
		Vector3 forward2 = pathDestination.transform.forward;
		Vector3 point = spline.spline.GetPoint(this.bool_2 ? 0.01f : 0.99f);
		point.y = base.transform.position.y;
		if (Vector3.Dot(forward, (point - base.transform.position).normalized) < 0f)
		{
			this.pathSpline_1 = spline;
			ReverseDirection reverseDirection;
			if (Vector3.Dot(forward, forward2) < 0f)
			{
				reverseDirection = ReverseDirection.back;
			}
			else
			{
				reverseDirection = ReverseDirection.front;
			}
			if (reverseDirection != ReverseDirection.front)
			{
				if (reverseDirection == ReverseDirection.back)
				{
					this.pathReverseData_0 = this.pathDestination_1.backReverseData;
				}
			}
			else
			{
				this.pathReverseData_0 = this.pathDestination_1.frontReverseData;
			}
			this.bool_4 = true;
			this.pathReversePart_0 = this.pathReverseData_0.reverseParts[0];
			this.method_17(this.pathReversePart_0.spline);
			if (this.pathReverseData_0.reverseParts.Count == 1)
			{
				this.bool_6 = false;
			}
			this.bool_3 = true;
			return;
		}
		this.bool_4 = false;
	}

	// Token: 0x06002FC9 RID: 12233 RVA: 0x00196411 File Offset: 0x00194611
	public bool method_21()
	{
		return this.bool_4 && this.pathReversePart_0.moveType == ReverseMoveType.backward;
	}

	// Token: 0x06002FCA RID: 12234 RVA: 0x0019642B File Offset: 0x0019462B
	public void method_22()
	{
		this.currentSpeed = 0f;
		this.float_0 = 0f;
		this.int_0 = 0;
	}

	// Token: 0x06002FCB RID: 12235 RVA: 0x0019644A File Offset: 0x0019464A
	public void method_23()
	{
		this.realAcceleration = 0f;
		this.float_2 = 0f;
		this.int_1 = 0;
	}

	// Token: 0x06002FCC RID: 12236 RVA: 0x003319CC File Offset: 0x0032FBCC
	public void method_24(float deltaTime)
	{
		float val = this.previousCurrentSpeed - this.currentSpeed;
		this.bodySpring.AddAccelerationLimitless(0, val);
		this.bodySpring.Update(deltaTime);
		Vector3 localEulerAngles = base.transform.localEulerAngles;
		localEulerAngles.x = this.bodySpring.GetValue(false).x;
		base.transform.localEulerAngles = localEulerAngles;
	}

	// Token: 0x06002FCD RID: 12237 RVA: 0x00331A30 File Offset: 0x0032FC30
	public float method_25(float newSpeed)
	{
		this.int_1++;
		if ((float)this.int_0 == this.float_1)
		{
			this.method_23();
			this.int_1 = 1;
		}
		this.float_2 += newSpeed;
		return this.float_2 / (float)this.int_1;
	}

	// Token: 0x04002560 RID: 9568
	[CompilerGenerated]
	private EBtrState ebtrState_0;

	// Token: 0x04002561 RID: 9569
	[CompilerGenerated]
	private EVehicleRouteState evehicleRouteState_0;

	// Token: 0x04002562 RID: 9570
	[CompilerGenerated]
	private bool bool_0;

	// Token: 0x04002563 RID: 9571
	public BTRBodySpring bodySpring = new BTRBodySpring();

	// Token: 0x04002564 RID: 9572
	public float currentSpeed;

	// Token: 0x04002565 RID: 9573
	public float previousCurrentSpeed;

	// Token: 0x04002566 RID: 9574
	private float float_0;

	// Token: 0x04002567 RID: 9575
	private float float_1 = 15f;

	// Token: 0x04002568 RID: 9576
	private int int_0;

	// Token: 0x04002569 RID: 9577
	public float realAcceleration;

	// Token: 0x0400256A RID: 9578
	private float float_2;

	// Token: 0x0400256B RID: 9579
	private float float_3 = 15f;

	// Token: 0x0400256C RID: 9580
	private int int_1;

	// Token: 0x0400256D RID: 9581
	public float timeToEndPause;

	// Token: 0x0400256E RID: 9582
	public MapPathConfig MapPathConfig;

	// Token: 0x0400256F RID: 9583
	[SerializeField]
	public PathConfig _currentPathConfig;

	// Token: 0x04002570 RID: 9584
	[CompilerGenerated]
	private MoveByPathType moveByPathType_0;

	// Token: 0x04002571 RID: 9585
	private Dictionary<string, PathPartBase> dictionary_0 = new Dictionary<string, PathPartBase>();

	// Token: 0x04002572 RID: 9586
	public GameObject turnCheckerObject;

	// Token: 0x04002573 RID: 9587
	public GameObject surfaceCheckerCenter;

	// Token: 0x04002574 RID: 9588
	public GameObject SurfaceCheckerFront;

	// Token: 0x04002575 RID: 9589
	public GameObject SurfaceCheckerBack;

	// Token: 0x04002576 RID: 9590
	public VehicleSuspension suspension;

	// Token: 0x04002577 RID: 9591
	public bool lookForward;

	// Token: 0x04002578 RID: 9592
	[CompilerGenerated]
	private EVehicleMoveDirection evehicleMoveDirection_0;

	// Token: 0x04002579 RID: 9593
	public float moveSpeed;

	// Token: 0x0400257A RID: 9594
	public float readyToDeparture = 10f;

	// Token: 0x0400257B RID: 9595
	public float checkTurnDistanceTime = 10f;

	// Token: 0x0400257C RID: 9596
	public float turnCheckSensitivity = 0.98f;

	// Token: 0x0400257D RID: 9597
	public float decreaseSpeedOnTurnLimit = 0.5f;

	// Token: 0x0400257E RID: 9598
	public float endSplineDecelerationDistance = 2f;

	// Token: 0x0400257F RID: 9599
	public float accelerationSpeed = 0.1f;

	// Token: 0x04002580 RID: 9600
	public float decelerationSpeed = 0.1f;

	// Token: 0x04002581 RID: 9601
	public float horizontalRotateLerp = 0.5f;

	// Token: 0x04002582 RID: 9602
	public float verticalRotateLerp = 0.2f;

	// Token: 0x04002583 RID: 9603
	public float snappingThresholdDistance = 2f;

	// Token: 0x04002584 RID: 9604
	private PathSpline pathSpline_0;

	// Token: 0x04002585 RID: 9605
	private PathSpline pathSpline_1;

	// Token: 0x04002586 RID: 9606
	private PathDestination pathDestination_0;

	// Token: 0x04002587 RID: 9607
	private PathDestination pathDestination_1;

	// Token: 0x04002588 RID: 9608
	private PathReverseData pathReverseData_0;

	// Token: 0x04002589 RID: 9609
	private PathReversePart pathReversePart_0;

	// Token: 0x0400258A RID: 9610
	private bool bool_1;

	// Token: 0x0400258B RID: 9611
	private bool bool_2 = true;

	// Token: 0x0400258C RID: 9612
	private bool bool_3;

	// Token: 0x0400258D RID: 9613
	private bool bool_4;

	// Token: 0x0400258E RID: 9614
	private bool bool_5 = true;

	// Token: 0x0400258F RID: 9615
	private bool bool_6 = true;

	// Token: 0x04002590 RID: 9616
	private bool bool_7;

	// Token: 0x04002591 RID: 9617
	private float float_4;

	// Token: 0x04002592 RID: 9618
	private float float_5;

	// Token: 0x04002593 RID: 9619
	private float float_6;

	// Token: 0x04002594 RID: 9620
	private float float_7;

	// Token: 0x04002595 RID: 9621
	private float float_8;

	// Token: 0x04002596 RID: 9622
	private float float_9;

	// Token: 0x04002597 RID: 9623
	private float float_10;

	// Token: 0x04002598 RID: 9624
	private float float_11;

	// Token: 0x04002599 RID: 9625
	private int int_2;

	// Token: 0x0400259A RID: 9626
	private int int_3;

	// Token: 0x0400259B RID: 9627
	private int int_4 = 4;

	// Token: 0x0400259C RID: 9628
	private float float_12 = 1f;

	// Token: 0x0400259D RID: 9629
	private float float_13;

	// Token: 0x0400259E RID: 9630
	private Vector3 vector3_0;

	// Token: 0x0400259F RID: 9631
	private Vector3 vector3_1;

	// Token: 0x040025A0 RID: 9632
	private Vector3 vector3_2;

	// Token: 0x040025A1 RID: 9633
	private bool bool_8;

	// Token: 0x040025A2 RID: 9634
	public Vector2 pauseDurationRange = new Vector2(20f, 25f);

	// Token: 0x040025A3 RID: 9635
	private bool bool_9;

	// Token: 0x040025A4 RID: 9636
	private bool bool_10;

	// Token: 0x040025A5 RID: 9637
	private float float_14;

	// Token: 0x040025A6 RID: 9638
	private float float_15;

	// Token: 0x040025A7 RID: 9639
	public float sendSpawnEventTime = 15f;

	// Token: 0x040025A8 RID: 9640
	public GDelegate32 IncomingToDestinationEvent;

	// Token: 0x040025A9 RID: 9641
	public GDelegate31 ReadyToDepartureEvent;
}
