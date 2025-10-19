using System;

// Token: 0x020004C3 RID: 1219
[Serializable]
public class BotGlobalsGrenadeSettings
{
	// Token: 0x0600290B RID: 10507 RVA: 0x00319D14 File Offset: 0x00317F14
	public BotGlobalsGrenadeSettings()
	{
		this.Update();
	}

	// Token: 0x0600290C RID: 10508 RVA: 0x00319EB4 File Offset: 0x003180B4
	public void Update()
	{
		this.CLOSE_TO_SMOKE_TO_SHOOT_SQRT = this.CLOSE_TO_SMOKE_TO_SHOOT * this.CLOSE_TO_SMOKE_TO_SHOOT;
		this.MAX_FLASHED_DIST_TO_SHOOT_SQRT = this.MAX_FLASHED_DIST_TO_SHOOT * this.MAX_FLASHED_DIST_TO_SHOOT;
		this.REQUEST_DIST_MUST_THROW_SQRT = this.REQUEST_DIST_MUST_THROW * this.REQUEST_DIST_MUST_THROW;
		this.RUN_AWAY_SQR = this.RUN_AWAY * this.RUN_AWAY;
		this.ADD_GRENADE_AS_DANGER_SQR = this.ADD_GRENADE_AS_DANGER * this.ADD_GRENADE_AS_DANGER;
		this.MIN_DIST_NOT_TO_THROW_SQR = this.MIN_DIST_NOT_TO_THROW * this.MIN_DIST_NOT_TO_THROW;
		this.MIN_THROW_GRENADE_DIST_SQRT = this.MIN_THROW_GRENADE_DIST * this.MIN_THROW_GRENADE_DIST;
	}

	// Token: 0x04001E99 RID: 7833
	[GAttribute4("Частота попыток проверить можно ли бросить гранату из за укрытия")]
	public float DELTA_NEXT_ATTEMPT_FROM_COVER = 5f;

	// Token: 0x04001E9A RID: 7834
	[GAttribute4("")]
	public float DELTA_NEXT_ATTEMPT = 10f;

	// Token: 0x04001E9B RID: 7835
	[GAttribute4("дистанция проверки нет ли рядом с точкой броска друзей или автора броска")]
	public float MIN_DIST_NOT_TO_THROW = 8f;

	// Token: 0x04001E9C RID: 7836
	[GAttribute4("Время когда считается что недавно бот бросал гранату (Нужно что бы знать что пора возвращатся в укрытие)")]
	public float NEAR_DELTA_THROW_TIME_SEC = 2f;

	// Token: 0x04001E9D RID: 7837
	[GAttribute4("Мин дистанция броска гранаты")]
	public float MIN_THROW_GRENADE_DIST = 12f;

	// Token: 0x04001E9E RID: 7838
	[GAttribute4("    public float MAX_THROW_GRENADE_DIST_SQRT;")]
	public float MIN_THROW_GRENADE_DIST_SQRT;

	// Token: 0x04001E9F RID: 7839
	[GAttribute4("")]
	public float MIN_DIST_NOT_TO_THROW_SQR;

	// Token: 0x04001EA0 RID: 7840
	[GAttribute4("Дистанция если бот биже нее к предполагаемому месту  попадания гранаты то он запишет точку в опастность")]
	public float RUN_AWAY = 15f;

	// Token: 0x04001EA1 RID: 7841
	[GAttribute4("")]
	public float RUN_AWAY_SQR;

	// Token: 0x04001EA2 RID: 7842
	[GAttribute4("Дистанция если бот биже нее к предполагаемому месту  попадания гранаты то он запишет точку в опастность")]
	public float ADD_GRENADE_AS_DANGER = 65f;

	// Token: 0x04001EA3 RID: 7843
	[GAttribute4("")]
	public float ADD_GRENADE_AS_DANGER_SQR;

	// Token: 0x04001EA4 RID: 7844
	[GAttribute4("Шанс увидеть летящую в бота гранату")]
	public float CHANCE_TO_NOTIFY_ENEMY_GR_100 = 95f;

	// Token: 0x04001EA5 RID: 7845
	[GAttribute4("Уровень разлета броска гранаты (Меньше == точнее)")]
	public float GrenadePerMeter = 0.25f;

	// Token: 0x04001EA6 RID: 7846
	[GAttribute4("")]
	public float REQUEST_DIST_MUST_THROW_SQRT;

	// Token: 0x04001EA7 RID: 7847
	[GAttribute4("Если дистанция меньше чем Х метров до точки броска и враг виден то реквест не прервется.")]
	public float REQUEST_DIST_MUST_THROW = 2f;

	// Token: 0x04001EA8 RID: 7848
	[GAttribute4("2 - Убегает от точного места гранаты   .  3 - убегает от предположительного места гранаты. остальное - убегает от средней точки.")]
	public int BEWARE_TYPE = 2;

	// Token: 0x04001EA9 RID: 7849
	[GAttribute4("Вероятность желания пострелять в дым.")]
	public float SHOOT_TO_SMOKE_CHANCE_100 = 50f;

	// Token: 0x04001EAA RID: 7850
	[GAttribute4("Шанс что будет будет убегать будучи зафлешенным, а не стрелять по точке если может.")]
	public float CHANCE_RUN_FLASHED_100;

	// Token: 0x04001EAB RID: 7851
	[GAttribute4("Если точка последней опастности ближе чем Х и бот в блайнде то он может по ней посрелять")]
	public float MAX_FLASHED_DIST_TO_SHOOT = 10f;

	// Token: 0x04001EAC RID: 7852
	[GAttribute4("")]
	public float MAX_FLASHED_DIST_TO_SHOOT_SQRT;

	// Token: 0x04001EAD RID: 7853
	[GAttribute4("Коэфицие на которое умножается время которое бот получит после расчетов слеповой грены")]
	public float FLASH_GRENADE_TIME_COEF = 0.2f;

	// Token: 0x04001EAE RID: 7854
	[GAttribute4("дымовой гранаты. Насколько бльше считается радиус для точек которые бот не будет занимать пока идет дым чем коллайдер дыма")]
	public float SIZE_SPOTTED_COEF = 2f;

	// Token: 0x04001EAF RID: 7855
	[GAttribute4("Коэфициент бота для привлечение внимания гранатой дымовой")]
	public float BE_ATTENTION_COEF = 4f;

	// Token: 0x04001EB0 RID: 7856
	[GAttribute4("Сколько секунд бот будет стрелять будучи зафлешеным")]
	public float TIME_SHOOT_TO_FLASH = 2f;

	// Token: 0x04001EB1 RID: 7857
	[GAttribute4("Как близко к источнику дыма должна быть подозрительность что бы туда начать стрелять.")]
	public float CLOSE_TO_SMOKE_TO_SHOOT = 5f;

	// Token: 0x04001EB2 RID: 7858
	[GAttribute4("")]
	public float CLOSE_TO_SMOKE_TO_SHOOT_SQRT;

	// Token: 0x04001EB3 RID: 7859
	[GAttribute4("Как давно в смоках должен был быть шум что бы туда пострелять")]
	public float CLOSE_TO_SMOKE_TIME_DELTA = 7f;

	// Token: 0x04001EB4 RID: 7860
	[GAttribute4("Частота проверки смоков.")]
	public float SMOKE_CHECK_DELTA = 1f;

	// Token: 0x04001EB5 RID: 7861
	[GAttribute4("Через стлько сек после броска точка опастности станет активной (бот будет на нее реагировать => убегать если надо) (раньше было в глобалсах)")]
	public float DELTA_GRENADE_START_TIME = 0.7f;

	// Token: 0x04001EB6 RID: 7862
	[GAttribute4("Бот перейдет в состояние Ambush если в его зоне кинули смока")]
	public float AMBUSH_IF_SMOKE_IN_ZONE_100 = 40f;

	// Token: 0x04001EB7 RID: 7863
	[GAttribute4("Через сколько секунд бот переейдет в свое прежнее состояние после смоков.")]
	public float AMBUSH_IF_SMOKE_RETURN_TO_ATTACK_SEC = 30f;

	// Token: 0x04001EB8 RID: 7864
	[GAttribute4("Бот НЕ будет убегать от гранат кинутых другими ботами")]
	public bool NO_RUN_FROM_AI_GRENADES = true;

	// Token: 0x04001EB9 RID: 7865
	[GAttribute4("")]
	public float MAX_THROW_POWER = 25f;

	// Token: 0x04001EBA RID: 7866
	[GAttribute4("точность броска гранаты . меньше-точнее")]
	public float GrenadePrecision;

	// Token: 0x04001EBB RID: 7867
	[GAttribute4("точность броска гранаты в порталы . меньше-точнее")]
	public float GRENADE_PRECISION_PORTALS = 0.01f;

	// Token: 0x04001EBC RID: 7868
	[GAttribute4("Остановится ли бот для броска гранаты. Если остановится бросит точнее, если нет - может кинуть не совсем туда куда хочет.")]
	public bool STOP_WHEN_THROW_GRENADE = true;

	// Token: 0x04001EBD RID: 7869
	[GAttribute4("Сколько секунд ождать посл броска своей световой гранаты что бы отвернуться")]
	public float WAIT_TIME_TURN_AWAY = 1.2f;

	// Token: 0x04001EBE RID: 7870
	[GAttribute4("На сколько оказывает подавление дымовая граната")]
	public float SMOKE_SUPPRESS_DELTA = 20f;

	// Token: 0x04001EBF RID: 7871
	[GAttribute4("На сколько оказывает подавление дамажащая граната")]
	public float DAMAGE_GRENADE_SUPPRESS_DELTA = 8f;

	// Token: 0x04001EC0 RID: 7872
	[GAttribute4("На сколько оказывает подавление светошумовая граната")]
	public float STUN_SUPPRESS_DELTA = 9f;

	// Token: 0x04001EC1 RID: 7873
	[GAttribute4("Если включено то граната будет вылетать не из руки а оттуда откуда бот предпосчитал что её надо броситть")]
	public bool CHEAT_START_GRENADE_PLACE;

	// Token: 0x04001EC2 RID: 7874
	[GAttribute4("Может ли бот кидать гранаты при прямом контакте с врагом")]
	public bool CAN_THROW_STRAIGHT_CONTACT = true;

	// Token: 0x04001EC3 RID: 7875
	[GAttribute4("Делей для прямого броска гранаты после первого контакта")]
	public float STRAIGHT_CONTACT_DELTA_SEC = -1f;

	// Token: 0x04001EC4 RID: 7876
	[GAttribute4("Базовый угл для расчета броска гранаты   ,1 - 45 градусов ,  2 - 25 градусов ,   3 - 65 градусов  , 4 - 15 градусов, 5 - 35, 6 - 55")]
	public int ANG_TYPE = 1;

	// Token: 0x04001EC5 RID: 7877
	[GAttribute4("Если цель находится на проценте пути дальше чем Х то бросок будет")]
	public float MIN_THROW_DIST_PERCENT_0_1 = 0.6f;

	// Token: 0x04001EC6 RID: 7878
	[GAttribute4("Насколько умножится длительность ослепления если бот был в найтвижене")]
	public float FLASH_MODIF_IS_NIGHTVISION = 2f;

	// Token: 0x04001EC7 RID: 7879
	[GAttribute4("Через сколько сек после первого контакта можно кидать гранату?")]
	public float FIRST_TIME_SEEN_DELTA_CAN_THROW;

	// Token: 0x04001EC8 RID: 7880
	[GAttribute4("Должен ли бот вставать когда кидает грену")]
	public bool SHALL_GETUP = true;

	// Token: 0x04001EC9 RID: 7881
	[GAttribute4("Может ли бот кидать грену лежа")]
	public bool CAN_LAY;

	// Token: 0x04001ECA RID: 7882
	[GAttribute4("бот не будет убегать от дымовой гранаты")]
	public bool IGNORE_SMOKE_GRENADE;

	// Token: 0x04001ECB RID: 7883
	[GAttribute4("Может ли кидать бот гранату из ShootFromPlace")]
	public bool CAN_THROW_FROM_ANY_PLACE = true;
}
