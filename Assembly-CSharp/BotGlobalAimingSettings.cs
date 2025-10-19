using System;

// Token: 0x020004BD RID: 1213
[Serializable]
public class BotGlobalAimingSettings
{
	// Token: 0x060028FF RID: 10495 RVA: 0x00319074 File Offset: 0x00317274
	public BotGlobalAimingSettings()
	{
		this.Update();
	}

	// Token: 0x06002900 RID: 10496 RVA: 0x00191EE4 File Offset: 0x001900E4
	public void Update()
	{
		this.RECALC_SQR_DIST = this.RECALC_DIST * this.RECALC_DIST;
	}

	// Token: 0x04001D59 RID: 7513
	[GAttribute4("Время для Максимальное улучшение стрельбы в зависимости от того как долго бот целиться")]
	public float MAX_AIM_PRECICING = 5f;

	// Token: 0x04001D5A RID: 7514
	[GAttribute4("Коэфициент скорость пристрелки. Больше == Лучше")]
	public float BETTER_PRECICING_COEF = 0.7f;

	// Token: 0x04001D5B RID: 7515
	[GAttribute4("дистанции при сдвижение на который прицеливание не прерветься по Y")]
	public float RECLC_Y_DIST = 1.2f;

	// Token: 0x04001D5C RID: 7516
	[GAttribute4("дистанции при сдвижение на который прицеливание не прерветься по XZ")]
	public float RECALC_DIST = 0.7f;

	// Token: 0x04001D5D RID: 7517
	[GAttribute4("    public float BASE_ANF_COEF = 7;")]
	public float RECALC_SQR_DIST;

	// Token: 0x04001D5E RID: 7518
	[GAttribute4("усиленное прицеливание когда выглядываешь за укрытия")]
	public float COEF_FROM_COVER = 0.85f;

	// Token: 0x04001D5F RID: 7519
	[GAttribute4("Время прицеливания умножается на этот коэфициент если чар паникует")]
	public float PANIC_COEF = 3.5f;

	// Token: 0x04001D60 RID: 7520
	[GAttribute4("Коэфициент увеличения разлета при панике")]
	public float PANIC_ACCURATY_COEF = 3f;

	// Token: 0x04001D61 RID: 7521
	[GAttribute4("Коэфициент улучшенного прицеливания")]
	public float HARD_AIM = 0.75f;

	// Token: 0x04001D62 RID: 7522
	[GAttribute4("шанс прицеливания по время стрельбы [0;100]")]
	public int HARD_AIM_CHANCE_100 = 100;

	// Token: 0x04001D63 RID: 7523
	[GAttribute4("Время паники при обычное")]
	public float PANIC_TIME = 6f;

	// Token: 0x04001D64 RID: 7524
	[GAttribute4("После скольки попыток доприцелится бот все равно переприцелится даже если было цель очень близко")]
	public int RECALC_MUST_TIME = 3;

	// Token: 0x04001D65 RID: 7525
	[GAttribute4("После скольки попыток доприцелится бот все равно переприцелится даже если было цель очень близко  min max")]
	public int RECALC_MUST_TIME_MIN = 1;

	// Token: 0x04001D66 RID: 7526
	[GAttribute4("После скольки попыток доприцелится бот все равно переприцелится даже если было цель очень близко  min max")]
	public int RECALC_MUST_TIME_MAX = 2;

	// Token: 0x04001D67 RID: 7527
	[GAttribute4("Время паники при попадании по боту.")]
	public float DAMAGE_PANIC_TIME = 25f;

	// Token: 0x04001D68 RID: 7528
	[GAttribute4("уровень стрельбы по опасной точке")]
	public float DANGER_UP_POINT = 1.3f;

	// Token: 0x04001D69 RID: 7529
	[GAttribute4("насколько лучше может стать стрельба от пристрелки - 0.15 == 85%.  0.5 == 50%  . 1 == 0%")]
	public float MAX_AIMING_UPGRADE_BY_TIME = 0.7f;

	// Token: 0x04001D6A RID: 7530
	[GAttribute4("это вероятность того что бот скосит стрельбу при попадании по нему. Альтернатива - ухудшить время прицеливания.")]
	public float DAMAGE_TO_DISCARD_AIM_0_100 = 86f;

	// Token: 0x04001D6B RID: 7531
	[GAttribute4("Минимальное ухудшение времени прицеливания")]
	public float MIN_TIME_DISCARD_AIM_SEC = 0.3f;

	// Token: 0x04001D6C RID: 7532
	[GAttribute4("Макс ухудшение времени прицеливания")]
	public float MAX_TIME_DISCARD_AIM_SEC = 1.3f;

	// Token: 0x04001D6D RID: 7533
	[GAttribute4("Коэфициент зависимости прицеливания в горизонтальной плоскости в зависимости от угла до цели")]
	public float XZ_COEF = 0.15f;

	// Token: 0x04001D6E RID: 7534
	[GAttribute4("Коэфициент зависимости прицеливания в горизонтальной плоскости в зависимости от угла до цели")]
	public float XZ_COEF_STATIONARY_BULLET = 0.15f;

	// Token: 0x04001D6F RID: 7535
	[GAttribute4("Коэфициент зависимости прицеливания в горизонтальной плоскости в зависимости от угла до цели")]
	public float XZ_COEF_STATIONARY_GRENADE = 0.25f;

	// Token: 0x04001D70 RID: 7536
	[GAttribute4("Сколько примерно нужно выстрелов по цели что бы поменять приоритет на стрельбу по ногам")]
	public int SHOOT_TO_CHANGE_PRIORITY = 5525;

	// Token: 0x04001D71 RID: 7537
	[GAttribute4("Базовое время прицеливания. Прибавляетя к результату полученному по формуле")]
	public float BOTTOM_COEF = 0.3f;

	// Token: 0x04001D72 RID: 7538
	[GAttribute4("Прибавляется к первому времени прицеливания в игрока ботом")]
	public float FIRST_CONTACT_ADD_SEC = 0.1f;

	// Token: 0x04001D73 RID: 7539
	[GAttribute4("шанс срабатывания задержки указанной в FIRST_CONTACT_ADD_SEC")]
	public float FIRST_CONTACT_ADD_CHANCE_100 = 80f;

	// Token: 0x04001D74 RID: 7540
	[GAttribute4("Базовое время, через которое бот отойдет от попадания по нему и перестанет афектить прицеливание")]
	public float BASE_HIT_AFFECTION_DELAY_SEC = 0.77f;

	// Token: 0x04001D75 RID: 7541
	[GAttribute4("Минимально насколько может отойти прицел от попадания в бота в градусах")]
	public float BASE_HIT_AFFECTION_MIN_ANG = 4f;

	// Token: 0x04001D76 RID: 7542
	[GAttribute4("Максимально насколько может отойти прицел от попадания в бота в градусах")]
	public float BASE_HIT_AFFECTION_MAX_ANG = 18f;

	// Token: 0x04001D77 RID: 7543
	[GAttribute4("Базовый сдвиг в метрах для прицеливания (пример: BASE_SHIEF=5 => значит на расстоянии 20 метров прицеливаться будет как на 20+5=25)")]
	public float BASE_SHIEF = 1f;

	// Token: 0x04001D78 RID: 7544
	[GAttribute4("Базовый сдвиг в метрах для прицеливания (пример: BASE_SHIEF=5 => значит на расстоянии 20 метров прицеливаться будет как на 20+5=25)")]
	public float BASE_SHIEF_STATIONARY_BULLET = 0.05f;

	// Token: 0x04001D79 RID: 7545
	[GAttribute4("Базовый сдвиг в метрах для прицеливания (пример: BASE_SHIEF=5 => значит на расстоянии 20 метров прицеливаться будет как на 20+5=25)")]
	public float BASE_SHIEF_STATIONARY_GRENADE = 0.05f;

	// Token: 0x04001D7A RID: 7546
	[GAttribute4("Настолько бот становится косее если он был поврежден")]
	public float SCATTERING_HAVE_DAMAGE_COEF = 2f;

	// Token: 0x04001D7B RID: 7547
	[GAttribute4("Модификатор зависимости прицеливанипя от дистанции не линейног (за линейность отвечает др. параметр).   //рекумендуемые знаечни 0.2..1.3.     //Меньше 1 - значит чем дальше тем будет точнее чем лнейная зависимость. Больше - косее.")]
	public float SCATTERING_DIST_MODIF = 0.8f;

	// Token: 0x04001D7C RID: 7548
	[GAttribute4(" Модификатор зависимости прицеливанипя от дистанции не линейног (за линейность отвечает др. параметр).   //рекумендуемые знаечни 0.2..1.3.     //Меньше 1 - значит чем дальше тем будет точнее чем лнейная зависимость. Больше - косее.")]
	public float SCATTERING_DIST_MODIF_CLOSE = 0.6f;

	// Token: 0x04001D7D RID: 7549
	[GAttribute4("default - в центр тушки // 1 - рандщомно + центр // 2 - рандомно кроме ног + центр // 3 - первая замеченная часть тела // 4 - рандщомно + центр + без головы // 5 - рандомно кроме ног + центр + без головы //6 - сначала голову")]
	public int AIMING_TYPE = 2;

	// Token: 0x04001D7E RID: 7550
	[GAttribute4("Если враг ближе чем Х то прицеливатся будем только в тело.")]
	public float DIST_TO_SHOOT_TO_CENTER = 3f;

	// Token: 0x04001D7F RID: 7551
	[GAttribute4("Если враг ближе чем Х то разлета не будет.")]
	public float DIST_TO_SHOOT_NO_OFFSET = 3f;

	// Token: 0x04001D80 RID: 7552
	[GAttribute4("Если больше 0 то используется сферкаст с указанным радиусом. Если меньше 0 то используется лайнкаст.")]
	public float SHPERE_FRIENDY_FIRE_SIZE = -1f;

	// Token: 0x04001D81 RID: 7553
	[GAttribute4("Настолько больше будет разлет если бот стреляет сходу")]
	public float COEF_IF_MOVE = 1.5f;

	// Token: 0x04001D82 RID: 7554
	[GAttribute4("Настолько дольше будет прицеливание если бот стреляет сходу")]
	public float TIME_COEF_IF_MOVE = 1.5f;

	// Token: 0x04001D83 RID: 7555
	[GAttribute4("Бот считается что двигается если он прошел за кадр больше чем Х")]
	public float BOT_MOVE_IF_DELTA = 0.01f;

	// Token: 0x04001D84 RID: 7556
	[GAttribute4("Шанс что следущем выстрелом бот промажет")]
	public float NEXT_SHOT_MISS_CHANCE_100 = 100f;

	// Token: 0x04001D85 RID: 7557
	[GAttribute4("Насколько выше выстрелит бот если захочет стрелять мимо")]
	public float NEXT_SHOT_MISS_Y_OFFSET = 1f;

	// Token: 0x04001D86 RID: 7558
	[GAttribute4("Шанс что бот будет включать фонарик когда целится")]
	public float ANYTIME_LIGHT_WHEN_AIM_100 = -1f;

	// Token: 0x04001D87 RID: 7559
	[GAttribute4("Через сколько секундр после первого замечания врага можно будет стрелять в любую часть тела")]
	public float ANY_PART_SHOOT_TIME = 900f;

	// Token: 0x04001D88 RID: 7560
	[GAttribute4("Дальность отступления назад для проверки возможности выстрела (Что бы нельзябыло просунуть ствол через дверь)")]
	public float WEAPON_ROOT_OFFSET = 0.35f;

	// Token: 0x04001D89 RID: 7561
	[GAttribute4("Минимальный урон что бы бот получил дебаффы от урона")]
	public float MIN_DAMAGE_TO_GET_HIT_AFFETS = 1f;

	// Token: 0x04001D8A RID: 7562
	[GAttribute4("Максимальное время прицеливания")]
	public float MAX_AIM_TIME = 1.5f;

	// Token: 0x04001D8B RID: 7563
	[GAttribute4("")]
	public float OFFSET_RECAL_ANYWAY_TIME = 1f;

	// Token: 0x04001D8C RID: 7564
	[GAttribute4("Уровень сжатия прицельной сферы сверху")]
	public float Y_TOP_OFFSET_COEF = 0.2f;

	// Token: 0x04001D8D RID: 7565
	[GAttribute4("Уровень сжатия прицельной сферы снизу")]
	public float Y_BOTTOM_OFFSET_COEF = 0.2f;

	// Token: 0x04001D8E RID: 7566
	[GAttribute4("Если враг уйдет дальше чем Х градусов в 1 сторону то  бот покинет стационар")]
	public float STATIONARY_LEAVE_HALF_DEGREE = 45f;

	// Token: 0x04001D8F RID: 7567
	[GAttribute4("Базовое кл-во попадаий мимо МИН")]
	public int BAD_SHOOTS_MIN;

	// Token: 0x04001D90 RID: 7568
	[GAttribute4("Базовое кл-во попадаий мимо МАКС")]
	public int BAD_SHOOTS_MAX;

	// Token: 0x04001D91 RID: 7569
	[GAttribute4("сли мы стреляем мимо, то бот настолько отлоит свой прицел от цели в метрах")]
	public float BAD_SHOOTS_OFFSET = 1f;

	// Token: 0x04001D92 RID: 7570
	[GAttribute4("Базовый коэфициент из формулы == N        N*ln(x/5+1.2)")]
	public float BAD_SHOOTS_MAIN_COEF = 1f;

	// Token: 0x04001D93 RID: 7571
	[GAttribute4("")]
	public float START_TIME_COEF = 1f;

	// Token: 0x04001D94 RID: 7572
	public float AIMING_ON_WAY = 50f;

	// Token: 0x04001D95 RID: 7573
	[GAttribute4("Дистанция до цели, при превышении которой при первом контакте бот промахивается, если видимость затруднена")]
	public float FIRST_CONTACT_HARD_TO_SEE_MISS_SHOOTS_DISTANCE = 60f;

	// Token: 0x04001D96 RID: 7574
	[GAttribute4("Количество выстрелов на которое промахивается бот при первом контакте, если видимость была затруднена")]
	public int FIRST_CONTACT_HARD_TO_SEE_MISS_SHOOTS_COUNT = 2;

	// Token: 0x04001D97 RID: 7575
	[GAttribute4("Если выстрелов меньше чем Х и другие параметры позволяют промахнуться то промах")]
	public int MISS_FIRST_SOOTS = 2;

	// Token: 0x04001D98 RID: 7576
	[GAttribute4("Максимальное кол-во обязательных промахов")]
	public int MISS_ON_START = 2;

	// Token: 0x04001D99 RID: 7577
	[GAttribute4("Дистанция обязательного промаха")]
	public float MISS_DIST = 95f;

	// Token: 0x04001D9A RID: 7578
	public BotUnderbarrelLauncherAimingSettings UnderbarrelLauncherAiming = new BotUnderbarrelLauncherAimingSettings();
}
