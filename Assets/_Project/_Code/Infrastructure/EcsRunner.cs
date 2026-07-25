using _Project._Code.Game.Asteroids.Factory;
using _Project._Code.Game.Asteroids.Systems;
using _Project._Code.Game.Collision.Systems;
using _Project._Code.Game.Common.Service;
using _Project._Code.Game.Common.Systems;
using _Project._Code.Game.Drag.System;
using _Project._Code.Game.Hero.Factory;
using _Project._Code.Game.Hero.System;
using _Project._Code.Game.Input.Systems;
using _Project._Code.Game.Level.Systems;
using _Project._Code.Game.Movement.Systems;
using _Project._Code.Game.Shooting.Factory;
using _Project._Code.Game.Shooting.Systems;
using _Project._Code.Game.View.Systems;
using _Project._Code.Infrastructure.StaticData;
using FFS.Libraries.StaticEcs.Unity;
using UnityEngine;

namespace _Project._Code.Infrastructure
{
    public class EcsRunner : MonoBehaviour
    {
        private void Start()
        {
            Application.targetFrameRate = 60;
            
            W.Create();
            
            W.Types().RegisterAll();
            UnityEventTypes.Register<WT>();
            
            InitializeServices();
            
            W.Initialize();
            
            GameSys.Create();

            
            GameSys.Add(new InitPlayerSystem());

            //Spawn
            GameSys.Add(new SpawnAsteroidOnStartSystem());
            GameSys.Add(new SpawnBulletSystem());
            
            GameSys.Add(new BindViewPrefabSystem());
            
            //Input
            GameSys.Add(new InitInputSystem());
            GameSys.Add(new EmitRotateInputSystem());
            GameSys.Add(new EmitMoveForwardInputSystem());
            GameSys.Add(new EmitShootInputSystem());
            
            //Movement
            GameSys.Add(new RotateDeltaMoveSystem());
            GameSys.Add(new SetAccelerateOnInputPlayerSystem());
            GameSys.Add(new AccelerateMoveSystem());
            GameSys.Add(new DirectionalDeltaMoveSystem());
            GameSys.Add(new ApplyDragSystem());

            //Level
            GameSys.Add(new EnsureLevelBoundsSystem());
            
            //UpdateTransform
            GameSys.Add(new UpdateTransformPositionSystem());
            GameSys.Add(new UpdateTransformRotationSystem());
            
            //MarkDestructed systems
            GameSys.Add(new DestructOnCollisionTriggerSystem());
            GameSys.Add(new SelfDestructTimerSystem());
            
            //Process Destructed
            GameSys.Add(new ProcessAsteroidDestructedSystem());

            //Destroy
            GameSys.Add(new CleanupDestructedSystem());
            
            GameSys.Initialize();
        }

        private void InitializeServices()
        {
            var staticDataService = new StaticDataService();
            staticDataService.Init();
            W.SetResource(staticDataService);
            
            W.SetResource(new TimeService());
            W.SetResource(new PlayerFactory());
            W.SetResource(new BulletFactory());
            W.SetResource(new AsteroidFactory());
            W.SetResource(new VFXFactory());
        }

        private void Update()
        {
            // Обновление всех систем — вызывается в каждом кадре
            GameSys.Update();
            // Продвижение трекинга изменений (изменения видны в следующем кадре)
            W.Tick();
        }

        private void OnDestroy()
        {
            
            // Уничтожение систем
            GameSys.Destroy();
            // Уничтожение мира и очистка всех данных
            W.Destroy();
        }
    }
}