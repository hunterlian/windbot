using System;
using System.Collections.Generic;
using System.Linq;
using YGOSharp.OCGWrapper.Enums;
using WindBot.Game;
using WindBot.Game.AI;

namespace WindBot.Game.AI.Decks
{
    // Dedicated fixed-deck baseline. All decisions are made on legal prompts.
    // Never inspect opponent hand/deck or facedown identities outside a revealed selection.
    [Deck("TODAI04", "AI_TODAI04", "Dedicated")]
    public sealed class TODAI04Executor : DefaultExecutor
    {
        private const int Faith=31560081, Snake=8131171, Jinzo=77585513,
            Kycoo=88240808, Exiled=74131780, Fiber=78706415, Lily=79575620,
            Airknight=18036057, Exarion=63749102, Don=76922029, Reaper=23205979,
            Blade=39507162, Breaker=71413901, Tribe=33184167, Lady=7572887,
            BLS=72989439, Swords=72302403, Pot=55144522, Change=4031928,
            Storm=19613556, Snatch=45986603, Confiscation=17375316,
            Sentry=42829885, MST=5318639, Painful=74191942, Nobleman=71044499,
            Burial=70828912, Goat=73915051, ROTA=32807846, Vortex=69162969,
            Dust=60082869, Call=97077563, Ring=83555666, Torrential=53582587,
            Bottomless=29401950, Armor=56120475;

        public TODAI04Executor(GameAI ai, Duel duel) : base(ai, duel)
        {
            // Do not inherit generic activation registrations.
            Executors.Clear();
            AddExecutor(ExecutorType.Activate, Pot, () => Bot.Deck.Count >= 2);
            AddExecutor(ExecutorType.Activate, Snake);
            AddExecutor(ExecutorType.Activate, Faith, RecoverSpell);
            AddExecutor(ExecutorType.Activate, Fiber);
            AddExecutor(ExecutorType.Activate, Don, DonEffect);
            AddExecutor(ExecutorType.Activate, Reaper);
            AddExecutor(ExecutorType.Activate, Kycoo, KycooEffect);
            AddExecutor(ExecutorType.Activate, Lily, LilyEffect);
            AddExecutor(ExecutorType.Activate, Exarion, Pierce);
            AddExecutor(ExecutorType.Activate, Lady, LadyEffect);
            AddExecutor(ExecutorType.Activate, Armor, ArmorEffect);
            AddExecutor(ExecutorType.Activate, Ring, RingEffect);
            AddExecutor(ExecutorType.Activate, Bottomless, DefaultBottomlessTrapHole);
            AddExecutor(ExecutorType.Activate, Torrential, TorrentialEffect);
            AddExecutor(ExecutorType.Activate, Storm, StormEffect);
            AddExecutor(ExecutorType.Activate, Confiscation, () => Bot.LifePoints > 1000 && Enemy.Hand.Count > 0);
            AddExecutor(ExecutorType.Activate, Sentry, () => Enemy.Hand.Count > 0);
            AddExecutor(ExecutorType.Activate, Painful, () => Bot.Deck.Count >= 5);
            AddExecutor(ExecutorType.Activate, Nobleman, NoblemanEffect);
            AddExecutor(ExecutorType.Activate, MST, BackrowEffect);
            AddExecutor(ExecutorType.Activate, Dust, BackrowEffect);
            AddExecutor(ExecutorType.Activate, Goat, DefaultScapegoat);
            AddExecutor(ExecutorType.Activate, Vortex, VortexEffect);
            AddExecutor(ExecutorType.Activate, Change, StealEffect);
            AddExecutor(ExecutorType.Activate, Snatch, StealEffect);
            AddExecutor(ExecutorType.Activate, ROTA, SearchWarrior);
            AddExecutor(ExecutorType.SpSummon, BLS, SummonBLS);
            AddExecutor(ExecutorType.Activate, BLS, BLSEffect);
            AddExecutor(ExecutorType.Activate, Burial, ReviveEffect);
            AddExecutor(ExecutorType.Activate, Call, ReviveEffect);
            AddExecutor(ExecutorType.Activate, Breaker, BreakerEffect);
            AddExecutor(ExecutorType.Activate, Exiled, ExiledEffect);
            AddExecutor(ExecutorType.Activate, Tribe, TribeEffect);
            AddExecutor(ExecutorType.Activate, Swords, SwordsEffect);

            AddExecutor(ExecutorType.Repos, FlipEffect);
            AddExecutor(ExecutorType.Summon, Jinzo, TributeSummon);
            AddExecutor(ExecutorType.Summon, Airknight, TributeSummon);
            AddExecutor(ExecutorType.Summon, Exiled, () => Enemy.GetMonsterCount() > 0 &&
                Enemy.GetMonsters().Any(c => Threat(c) >= 5));
            AddExecutor(ExecutorType.Summon, Tribe, () => BestRaceGain() >= 2 &&
                Bot.Hand.Count > 1);
            AddExecutor(ExecutorType.Summon, Breaker, () => Enemy.GetSpellCount() > 0 || CanPressure(1900));
            AddExecutor(ExecutorType.Summon, Don, () => Enemy.GetMonsterCount() == 0 && !Util.IsTurn1OrMain2());
            AddExecutor(ExecutorType.SummonOrSet, Kycoo, () => true);
            AddExecutor(ExecutorType.SummonOrSet, Exarion, () => true);
            AddExecutor(ExecutorType.SummonOrSet, Blade, () => true);
            AddExecutor(ExecutorType.SummonOrSet, Lady, () => true);
            AddExecutor(ExecutorType.MonsterSet, Faith, () => Bot.GetMonsterCount() == 0 || Bot.GetGraveyardSpells().Count > 0);
            AddExecutor(ExecutorType.MonsterSet, Reaper, () => Bot.GetMonsterCount() == 0);
            AddExecutor(ExecutorType.MonsterSet, Fiber, () => Bot.GetMonsterCount() == 0 && ResetGain() >= 0);
            AddExecutor(ExecutorType.SummonOrSet, Breaker, () => Bot.GetMonsterCount() == 0 || CanPressure(1900));
            AddExecutor(ExecutorType.SummonOrSet, Tribe, () => Bot.GetMonsterCount() == 0 || CanPressure(1600));
            AddExecutor(ExecutorType.SummonOrSet, Don, () => Bot.GetMonsterCount() == 0 || CanPressure(1400));
            AddExecutor(ExecutorType.MonsterSet, Lily, () => Bot.GetMonsterCount() == 0);
            AddExecutor(ExecutorType.MonsterSet, Snake, () => Bot.GetMonsterCount() == 0);
            AddExecutor(ExecutorType.MonsterSet, Exiled, () => Bot.GetMonsterCount() == 0);
            AddExecutor(ExecutorType.Repos, SafeRepos);
            AddExecutor(ExecutorType.SpellSet, SetBackrow);
        }

        public override bool OnSelectHand() { return true; }

        private static int Value(int id)
        {
            switch(id)
            {
                case BLS: case Pot: case Painful: return 10;
                case Change: case Snatch: case Faith: case Storm: return 8;
                case Sentry: case Confiscation: case Tribe: case Breaker: case Lady:
                case Jinzo: case Torrential: case Ring: return 7;
                case Snake: case Fiber: case Exiled: case Kycoo: case Airknight:
                case Burial: case Call: case ROTA: case Nobleman: return 6;
                case Reaper: case Lily: case Don: case Exarion: case Blade:
                case Vortex: case Swords: case MST: case Dust: case Bottomless:
                case Armor: case Goat: return 5;
                default: return 2;
            }
        }

        // Never consult Id, Attack, Race, Data etc. of unrevealed opposing field cards.
        private static int Threat(ClientCard c)
        {
            if (c == null) return 0;
            if (c.IsFacedown()) return 4;
            if (!c.IsMonster()) return 3;
            if (c.Id == BLS || c.Id == Jinzo) return 10;
            if (c.Id == Reaper || c.Id == Tribe || c.Id == Lily) return 7;
            return Math.Max(1, Value(c.Id) - 2) + Math.Max(0, c.Attack / 1200);
        }

        private static int BoardValue(IEnumerable<ClientCard> cards)
        { return cards.Sum(c => Threat(c)); }

        private int ResetGain()
        {
            return Enemy.Hand.Count + Enemy.GetMonsterCount() + Enemy.GetSpellCount()
                 - Bot.Hand.Count - Bot.GetMonsterCount() - Bot.GetSpellCount();
        }
        private int EnemyPower()
        {
            return Enemy.GetFaceupMonsters().Where(c=>c.IsAttack()).Sum(c=>Math.Max(0,c.Attack));
        }
        private bool CanPressure(int attack)
        {
            return !Enemy.GetFaceupMonsters().Any(c => c.IsAttack() && c.Attack >= attack);
        }
        private bool SetBackrow()
        {
            if (Bot.GetSpellCount() >= 3) return false;
            if (!Card.IsTrap() && !Card.HasType(CardType.QuickPlay)) return false;
            // Keep MST in hand unless we need a chainable answer; preserve a hand for Tribe.
            if (Card.Id == MST && Bot.Hand.Count <= 3) return false;
            if (Bot.HasInMonstersZone(Jinzo, true, false, true) && Card.IsTrap()) return false;
            return true;
        }
        private bool FlipEffect()
        {
            if (!Card.IsFacedown()) return false;
            if (Card.Id == Faith) return Bot.GetGraveyardSpells().Count > 0;
            return Card.Id == Fiber && (ResetGain() >= 1 || Bot.LifePoints <= EnemyPower());
        }
        private bool SafeRepos()
        {
            // Never flip a protected set card through the generic reposition fallback.
            if(Card.IsFacedown()) return false;
            if(Card.Id==Reaper) return Card.IsDefense() && Enemy.GetMonsterCount()==0 && !Util.IsTurn1OrMain2();
            if(Card.IsAttack()) return !CanPressure(Card.Attack) && Card.Defense>Card.Attack;
            return !Util.IsTurn1OrMain2() && CanPressure(Card.Attack) && Card.Attack>0;
        }
        public override bool OnSelectBattleReplay()
        {
            var a=Bot.BattlingMonster;
            if(a==null) return false;
            var defenders=Enemy.GetMonsters();
            if(defenders.Count==0) return true;
            return defenders.Any(c=>c.IsFacedown() ? a.Attack>=1600 || a.Id==Lady :
                c.Id!=Reaper && a.Attack>c.GetDefensePower() || a.Id==Lady && c.IsCode(Reaper,BLS,Jinzo));
        }
        public override bool OnPreActivate(ClientCard card)
        {
            // Only examine public, face-up Jinzo for trap suppression.
            return !card.IsTrap() || !Bot.GetFaceupMonsters().Concat(Enemy.GetFaceupMonsters())
                .Any(c=>c.Id==Jinzo && !c.IsDisabled());
        }
        private bool RecoverSpell()
        {
            var target = Bot.GetGraveyardSpells().OrderByDescending(c => SpellValue(c.Id)).FirstOrDefault();
            if (target == null) return false;
            AI.SelectCard(target);
            return true;
        }
        private int SpellValue(int id)
        {
            if(id == Storm) return Enemy.GetSpellCount() > Bot.GetSpellCount() ? 12 : 4;
            if(id == Nobleman) return Enemy.GetMonsters().Any(c=>c.IsFacedown()) ? 9 : 4;
            if(id == Change || id == Snatch) return Enemy.GetMonsterCount()>0 ? 10 : 5;
            if(id == Painful && Bot.Deck.Count<5) return 0;
            if(id == Pot && Bot.Deck.Count<2) return 0;
            return Value(id);
        }
        private bool StormEffect()
        {
            return Enemy.GetSpellCount() > 0 && (Enemy.GetSpellCount() > Bot.GetSpellCount() ||
                Enemy.GetSpells().Any(c=>c.IsFaceup() && c.Id==Snatch));
        }
        private bool BackrowEffect()
        {
            var visible=Enemy.GetSpells().FirstOrDefault(c=>c.IsFaceup() &&
                c.IsCode(Snatch, Call, Burial, Swords) && !Duel.CurrentChain.Contains(c));
            if (visible != null) { AI.SelectCard(visible); return true; }
            // Destroying an already activated normal/quick-play spell or normal trap is not negation.
            if (Duel.CurrentChain.Count > 0 && !DefaultOnBecomeTarget()) return false;
            if (Duel.Player != 0 && Duel.Phase != DuelPhase.End && !DefaultOnBecomeTarget()) return false;
            var target=Enemy.GetSpells().FirstOrDefault(c=>c.IsFacedown() && !Duel.CurrentChain.Contains(c));
            if (target == null) return false;
            if (Duel.Player == 0 && Bot.GetMonsterCount()==0 && !Bot.Hand.Any(c=>c.IsMonster()) &&
                !DefaultOnBecomeTarget()) return false;
            AI.SelectCard(target); return true;
        }
        private bool NoblemanEffect()
        {
            var target=Enemy.GetMonsters().FirstOrDefault(c=>c.IsFacedown());
            if(target==null) return false;
            AI.SelectCard(target); return true;
        }
        private bool StealEffect()
        {
            var target=Enemy.GetFaceupMonsters().Where(c=>c.Id != Reaper)
                .OrderByDescending(c=>Threat(c)).FirstOrDefault();
            // Change of Heart can also steal a set monster without knowing its identity.
            if (target==null && Card.Id==Change && !Util.IsTurn1OrMain2())
                target=Enemy.GetMonsters().FirstOrDefault(c=>c.IsFacedown());
            if(target==null) return false;
            if(Card.Id==Change && Util.IsTurn1OrMain2() &&
                !Bot.Hand.Any(c=>c.IsCode(Jinzo,Airknight))) return false;
            AI.SelectCard(target); return true;
        }
        private bool SearchWarrior()
        {
            AI.SelectCard(Lady, Exiled, Blade, Don);
            return true;
        }
        private bool SwordsEffect()
        {
            return EnemyPower() >= Bot.LifePoints ||
                (Enemy.GetMonsterCount() > Bot.GetMonsterCount() &&
                Enemy.GetFaceupMonsters().Any(c=>c.IsAttack() && !Bot.GetFaceupMonsters().Any(b=>b.Attack>c.Attack)));
        }
        private bool VortexEffect()
        {
            var targets=Enemy.GetFaceupMonsters();
            return Bot.Hand.Count>1 && (targets.Count>=2 ||
                targets.Any(c=>Threat(c)>=8) && Bot.HasInHand(Snake) ||
                EnemyPower()>=Bot.LifePoints);
        }
        private bool SummonBLS()
        {
            // A legal summon must still be worth investing two graveyard cards.
            var light=Bot.GetGraveyardMonsters().Where(c=>c.HasAttribute(CardAttribute.Light)).ToList();
            var dark=Bot.GetGraveyardMonsters().Where(c=>c.HasAttribute(CardAttribute.Dark)).ToList();
            if(light.Count==0 || dark.Count==0) return false;
            if(Duel.Turn==1 && Enemy.GetMonsterCount()==0 && Bot.GetMonsterCount()>0) return false;
            return Enemy.GetMonsterCount()>0 || !Util.IsTurn1OrMain2();
        }
        private bool BLSEffect()
        {
            if(ActivateDescription==Util.GetStringId(BLS,2)) return true;
            if(ActivateDescription!=Util.GetStringId(BLS,1) && ActivateDescription!=Util.GetStringId(BLS,0))
                return false;
            // Legacy and current scripts can number options differently.
            if(Duel.Phase!=DuelPhase.Main1 && Duel.Phase!=DuelPhase.Main2) return true;
            var target=Enemy.GetMonsters().Where(c=>c.IsFacedown() || c.IsFaceup() &&
                (c.Id==Reaper || c.Id==BLS || c.Attack>=3000 || c.IsDefense() && c.Defense>=3000))
                .OrderByDescending(c=>Threat(c)).FirstOrDefault();
            if(target==null) return false;
            if(!Util.IsTurn1OrMain2() && Enemy.GetMonsterCount()==1 && target.IsFacedown() &&
                Enemy.LifePoints<=3000) return false;
            AI.SelectCard(target); return true;
        }
        private bool ReviveEffect()
        {
            if(Card.Id==Burial && Bot.LifePoints<=800) return false;
            if(Card.Id==Call && Duel.Player==1 && Duel.Phase!=DuelPhase.End &&
                !DefaultOnBecomeTarget() && EnemyPower()<Bot.LifePoints) return false;
            var target=Bot.GetGraveyardMonsters().Where(c=>c.Id!=Reaper && c.IsCanRevive() &&
                (c.Attack>=1500 || c.Id==Jinzo)).OrderByDescending(c=>c.Id==Jinzo && Card.Id!=Call ? 3500 : c.Attack).FirstOrDefault();
            if(target==null || (Card.Id==Call && target.Id==Jinzo && Bot.GetMonsterCount()>0)) return false;
            AI.SelectCard(target); return true;
        }
        private bool BreakerEffect()
        {
            if(Card.Attack<1900) return true; // Counter placement is mandatory in applicable scripts.
            return BackrowEffect();
        }
        private bool ExiledEffect()
        {
            var target=Enemy.GetMonsters().OrderByDescending(c=>Threat(c)).FirstOrDefault();
            if(target==null) return false;
            if(!target.IsFacedown() && target.IsAttack() && target.Attack<1000 && Bot.GetMonsterCount()>1)
                return false;
            AI.SelectCard(target); return true;
        }
        private int RaceGain(int race)
        {
            return Enemy.GetFaceupMonsters().Where(c=>c.Race==race).Sum(c=>Threat(c))
                - Bot.GetFaceupMonsters().Where(c=>c.Race==race).Sum(c=>Threat(c));
        }
        private int BestRaceGain()
        {
            return Enemy.GetFaceupMonsters().Select(c=>RaceGain(c.Race)).DefaultIfEmpty(0).Max();
        }
        private bool TribeEffect()
        {
            var target=Enemy.GetFaceupMonsters().OrderByDescending(c=>RaceGain(c.Race)).FirstOrDefault();
            if(target==null || RaceGain(target.Race)<(Bot.HasInHand(Snake)?2:5)) return false;
            AI.SelectRace((CardRace)target.Race);
            AI.SelectCard(Bot.Hand.Where(c=>c!=Card).OrderBy(c=>DiscardValue(c)).ToList());
            return true;
        }
        private int DiscardValue(ClientCard c)
        {
            if(c.Id==Snake) return -10;
            int score=Value(c.Id);
            if(Bot.Hand.Count(x=>x.Id==c.Id)>1) score-=2;
            if(c.IsMonster() && Bot.HasInHand(BLS) &&
                !Bot.GetGraveyardMonsters().Any(x=>x.Attribute==c.Attribute) &&
                (c.HasAttribute(CardAttribute.Light)||c.HasAttribute(CardAttribute.Dark))) score-=3;
            return score;
        }
        private bool TributeSummon()
        {
            var tribute=Bot.GetMonsters().Where(c=>!c.IsCode(Faith,Fiber,BLS))
                .OrderBy(c=>c.IsFacedown()?8:Threat(c)).FirstOrDefault();
            if(tribute==null) return false;
            if(Card.Id==Jinzo && Enemy.GetSpellCount()>=2) { AI.SelectCard(tribute); return true; }
            if(Card.Id==Airknight && Enemy.GetFaceupMonsters().Any(c=>c.IsDefense()&&c.Defense<1900))
            { AI.SelectCard(tribute); return true; }
            if(tribute.IsFaceup() && tribute.Attack<1000 && CanPressure(Card.Attack))
            { AI.SelectCard(tribute); return true; }
            return false;
        }
        private bool ArmorEffect()
        {
            var attacker=Enemy.BattlingMonster;
            return attacker!=null && (Bot.BattlingMonster==null || attacker.Attack>=Bot.BattlingMonster.GetDefensePower());
        }
        private bool RingEffect()
        {
            var targets=Enemy.GetFaceupMonsters().Where(c=>c.Attack<Bot.LifePoints)
                .OrderByDescending(c=>Threat(c)).ToList();
            var target=targets.FirstOrDefault(c=>c.Attack>=Enemy.LifePoints);
            if(target==null) target=targets.FirstOrDefault(c=>Threat(c)>=7 ||
                EnemyPower()>=Bot.LifePoints || DefaultOnBecomeTarget());
            if(target==null) return false;
            AI.SelectCard(target); return true;
        }
        private bool TorrentialEffect()
        {
            if(Duel.LastSummonPlayer!=1 || Util.HasChainedTrap(0)) return false;
            return BoardValue(Enemy.GetMonsters())-BoardValue(Bot.GetMonsters())>=4 ||
                EnemyPower()>=Bot.LifePoints;
        }
        private bool DonEffect()
        {
            AI.SelectOption(Enemy.Hand.Count>0?0:1);
            return true;
        }
        private bool KycooEffect()
        {
            return Enemy.GetGraveyardMonsters().Count>0;
        }
        private bool LadyEffect()
        {
            var target=Enemy.BattlingMonster;
            if(target==null || target.IsFacedown()) return false;
            return target.Id==Reaper || target.Id==BLS || target.Id==Jinzo ||
                target.GetDefensePower()>=Card.Attack;
        }
        private bool LilyEffect()
        {
            if(Bot.LifePoints<=2000) return false;
            var target=Enemy.BattlingMonster;
            if(target==null) return Card.IsAttack() && Enemy.LifePoints<=Card.Attack+3000 &&
                Enemy.LifePoints>Card.Attack;
            if(target.IsFacedown()) return false;
            int power=target.GetDefensePower();
            return power>=Card.Attack && power<Card.Attack+3000;
        }
        private bool Pierce()
        {
            var target=Enemy.BattlingMonster;
            // Unknown defense may be 2000; never inspect its real statistics.
            return target!=null && target.IsFaceup() && target.IsDefense() &&
                target.Defense<Card.Attack-400;
        }

        public override bool OnSelectMonsterSummonOrSet(ClientCard c)
        {
            if(c.Id==Faith || c.Id==Fiber || c.Id==Snake || c.Id==Reaper) return true;
            if(c.Id==Breaker) return false;
            if(c.Id==Lady && !CanPressure(c.Attack)) return false;
            return !CanPressure(c.Attack) && c.Defense>=c.Attack;
        }
        public override CardPosition OnSelectPosition(int cardId, IList<CardPosition> positions)
        {
            if(cardId==Reaper || cardId==Snake || cardId==Faith || cardId==Fiber)
                if(positions.Contains(CardPosition.FaceUpDefence)) return CardPosition.FaceUpDefence;
            if(positions.Contains(CardPosition.FaceUpAttack)) return CardPosition.FaceUpAttack;
            return base.OnSelectPosition(cardId, positions);
        }
        public override IList<ClientCard> OnSelectTribute(IList<ClientCard> cards,int min,int max,int hint,bool cancelable)
        {
            return cards.OrderBy(c=>c.IsCode(Faith,Fiber,BLS)?20:Threat(c)).Take(min).ToList();
        }
        public override IList<ClientCard> OnSelectCard(IList<ClientCard> cards,int min,int max,int hint,bool cancelable)
        {
            if(cards.Count==0) return base.OnSelectCard(cards,min,max,hint,cancelable);
            var chain=Duel.GetCurrentSolvingChainInfo();
            if(chain!=null && chain.IsActivateCode(Painful))
            {
                if(chain.ActivatePlayer==0 && min==5)
                {
                    // Choose a usable five-card bundle, with Snake and light/dark fuel.
                    var result=new List<ClientCard>();
                    foreach(int id in new[]{Snake,Lady,Faith,Kycoo,Tribe,Exiled,Blade})
                    {
                        var c=cards.FirstOrDefault(x=>x.Id==id && !result.Contains(x));
                        if(c!=null && result.Count<min) result.Add(c);
                    }
                    result.AddRange(cards.Where(c=>!result.Contains(c)).OrderByDescending(c=>Value(c.Id)).Take(min-result.Count));
                    return result;
                }
                if(chain.ActivatePlayer==1 && min==1)
                    return cards.OrderBy(c=>Value(c.Id)).Take(1).ToList();
            }
            if(chain!=null && chain.ActivatePlayer==0 && chain.IsActivateCode(Confiscation) &&
                cards.All(c=>c.Controller==1 && c.Location==CardLocation.Hand))
                return cards.OrderByDescending(c=>c.Id==Snake?-10:Value(c.Id)).Take(min).ToList();
            if(chain!=null && chain.ActivatePlayer==0 && chain.IsActivateCode(Sentry) &&
                cards.All(c=>c.Controller==1 && c.Location==CardLocation.Hand))
                return cards.OrderByDescending(c=>Value(c.Id)).Take(min).ToList();
            if(hint==HintMsg.Discard && cards.All(c=>c.Controller==0 && c.Location==CardLocation.Hand))
                return cards.OrderBy(c=>DiscardValue(c)).Take(min).ToList();
            if(hint==HintMsg.Remove && cards.All(c=>c.Controller==0 && c.Location==CardLocation.Grave))
            {
                if(min==2)
                {
                    var l=cards.Where(c=>c.HasAttribute(CardAttribute.Light)).OrderBy(c=>Value(c.Id)).FirstOrDefault();
                    var d=cards.Where(c=>c.HasAttribute(CardAttribute.Dark)).OrderBy(c=>c.Id==Snake?99:Value(c.Id)).FirstOrDefault();
                    if(l!=null && d!=null) return new List<ClientCard>{l,d};
                }
                if(min==1) return cards.OrderBy(c=>c.Id==Snake?99:Value(c.Id)).Take(1).ToList();
            }
            if(chain!=null && chain.ActivatePlayer==0 && chain.IsActivateCode(Kycoo) && hint==HintMsg.Remove)
                return cards.OrderByDescending(c=>c.Id==Snake?20:Value(c.Id)).Take(max).ToList();
            return base.OnSelectCard(cards,min,max,hint,cancelable);
        }
        public override ClientCard OnSelectAttacker(IList<ClientCard> attackers,IList<ClientCard> defenders)
        {
            // Stronger attack into unknown defenders, but probe with expendable monsters before BLS.
            if(defenders.Count==0)
                return attackers.OrderByDescending(c=>c.Attack>=Enemy.LifePoints?10000:c.Id==Don?6000:c.Id==Reaper?5000:c.Attack).FirstOrDefault();
            return attackers.OrderByDescending(c=>c.Id==BLS && Enemy.GetSpellCount()>0?0:c.Attack).FirstOrDefault();
        }
        public override BattlePhaseAction OnSelectAttackTarget(ClientCard attacker,IList<ClientCard> defenders)
        {
            if(attacker.CanDirectAttack && attacker.Attack>=Enemy.LifePoints) return AI.Attack(attacker,null);
            var target=defenders.Where(c=>c.IsFaceup() && c.Id!=Reaper &&
                (attacker.Attack>c.GetDefensePower() || attacker.Id==Lady && c.Id==BLS))
                .OrderByDescending(c=>Threat(c)).FirstOrDefault();
            if(target!=null) return AI.Attack(attacker,target);
            if(attacker.CanDirectAttack) return AI.Attack(attacker,null);
            target=defenders.FirstOrDefault(c=>c.IsFacedown());
            if(target!=null && (attacker.Attack>=1600 || attacker.Id==Lady || attacker.Id==Airknight))
                return AI.Attack(attacker,target);
            if(attacker.Id==Lady)
            {
                target=defenders.FirstOrDefault(c=>c.IsFaceup() && c.IsCode(Reaper,Jinzo,BLS));
                if(target!=null && Bot.LifePoints>Math.Max(0,target.Attack-attacker.Attack))
                    return AI.Attack(attacker,target);
            }
            return null;
        }
    }
}
