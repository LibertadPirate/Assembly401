using System;
using EFT;
using UnityEngine;

// Token: 0x02000151 RID: 337
public class GClass395
{
	// Token: 0x060008B1 RID: 2225 RVA: 0x0028935C File Offset: 0x0028755C
	public void Update(BotOwner _owner)
	{
		if (!_owner.Memory.GoalTarget.HavePlaceTarget() || !_owner.Memory.GoalTarget.GoalTarget.IsCome)
		{
			return;
		}
		if (this.Float_0 > Time.time)
		{
			return;
		}
		_owner.BotLight.TurnOn(false);
		if (_owner.Memory.LastEnemy != null && Time.time - _owner.Memory.LastEnemyTimeSeen < _owner.Settings.FileSettings.Cover.LOOK_LAST_ENEMY_POS_LOOKAROUND)
		{
			_owner.Steering.LookToPoint(_owner.Memory.LastEnemy.EnemyLastPosition);
			return;
		}
		if (this.Nullable_0 != null && this.Int_0 >= 0 && (double)Time.time - _owner.Memory.GoalTarget.CreatedTime > (double)_owner.Settings.FileSettings.Look.MIN_LOOK_AROUD_TIME)
		{
			_owner.Memory.GoalTarget.PointLookComplete(this.Int_0);
			this.Nullable_0 = null;
		}
		if (this.Nullable_0 == null)
		{
			this.Int_0 = _owner.Memory.GoalTarget.GoalTarget.GetPointToLook(out this.Nullable_0);
			if (this.Nullable_0 == null)
			{
				if ((double)Time.time - _owner.Memory.GoalTarget.CreatedTime > 15.0)
				{
					_owner.BotsGroup.PointChecked(_owner.Memory.GoalTarget.GoalTarget);
					_owner.Memory.GoalTarget.Clear();
				}
				this.Nullable_0 = null;
				this.Int_0 = -1;
				this.Float_0 = 0f;
				return;
			}
			_owner.Steering.LookToPoint(this.Nullable_0.Value, 30f);
			float num = _owner.Settings.FileSettings.Look.LOOK_AROUND_DELTA * (UnityEngine.Random.value + 0.5f);
			this.Float_0 = num * _owner.Settings.FileSettings.Look.LOOK_AROUND_DELTA + Time.time;
		}
	}

	// Token: 0x0400079C RID: 1948
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400079D RID: 1949
	[NonSerialized]
	public Vector3? Nullable_0;

	// Token: 0x0400079E RID: 1950
	[NonSerialized]
	public float Float_0;
}
