using _Project._Code.Common;
using _Project._Code.Hero;
using _Project._Code.Hero.Factory;
using _Project._Code.Input;
using _Project._Code.Input.Systems;
using _Project._Code.Movement.Systems;
using _Project._Code.Shooting.Factory;
using _Project._Code.Shooting.Systems;
using _Project._Code.StaticData;
using _Project._Code.View.Systems;
using UnityEngine;

namespace _Project._Code
{
    public class EcsRunner : MonoBehaviour
    {
        private void Start()
        {
            Application.targetFrameRate = 60;
            
            W.Create();
            
            W.Types().RegisterAll();
            
            InitializeServices();
            
            W.Initialize();
            

            // Создаем и настраиваем системы
            GameSys.Create();

            GameSys.Add(new InitPlayerSystem());

            GameSys.Add(new BindViewPrefabSystem());
            //Input
            GameSys.Add(new InitInputSystem());
            GameSys.Add(new EmitRotateInputSystem());
            GameSys.Add(new EmitMoveForwardInputSystem());
            GameSys.Add(new EmitShootInputSystem());
            
            //Movement
            GameSys.Add(new RotateDeltaMoveSystem());
            GameSys.Add(new AlignMoveDirectionWithRotationSystem());
            GameSys.Add(new ToggleIsMovableIfInputPlayerSystem());
            GameSys.Add(new DirectionalDeltaMoveSystem());

            //UpdateTransform
            GameSys.Add(new UpdateTransformPositionSystem());
            GameSys.Add(new UpdateTransformRotationSystem());
            
            //Shooting
            GameSys.Add(new SpawnBulletSystem());
            
            GameSys.Initialize();

            // Создание сущности с компонентами
            /*var entity = W.NewEntity<Default>().Set(
                new Position { Value = Vector3.Zero },
                new Direction { Value = Vector3.UnitX },
                new Velocity { Value = 1f }
            );*/
            
        }

        private void InitializeServices()
        {
            var staticDataService = new StaticDataService();
            staticDataService.Init();
            W.SetResource(staticDataService);
            
            W.SetResource(new TimeService());
            W.SetResource(new PlayerFactory());
            W.SetResource(new BulletFactory());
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