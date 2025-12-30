using Artemis.Core.LayerBrushes;
using Artemis.Plugins.LayerBrushes.SnakeLayerBrush.LayerBrushes.PropertyGroups;
using Serilog;
using SkiaSharp;
using System;
using System.Collections.Generic;

namespace Artemis.Plugins.LayerBrushes.SnakeLayerBrush.LayerBrushes;

public class Snake(ILogger logger) : LayerBrush<SnakePropertyGroup>
{
    private readonly ILogger _logger = logger;
    private readonly Random _rng = new();

    private List<SKPointI> _snake = new();
    private SKPointI _direction;
    private SKPointI _food;

    private double _tickTimer;
    private double _tickRate = 0.01;

    private readonly SKPointI[] _directions = {
        new (0, 1),
        new (1, 0),
        new (0, -1),
        new (-1, 0),
    };

    public override void EnableLayerBrush()
    {
        Restart();
    }

    public override void DisableLayerBrush()
    {

    }

    public override void Update(double deltaTime)
    {
        _tickTimer += deltaTime;

        if (_tickTimer < _tickRate)
            return;

        _tickTimer = 0;

        UpdateSnake();
    }

    public override void Render(SKCanvas canvas, SKRect bounds, SKPaint paint)
    {
        int gridWidth = Properties.GridWidth.CurrentValue;
        int gridHeight = Properties.GridHeight.CurrentValue;

        float cellW = bounds.Width / gridWidth;
        float cellH = bounds.Height / gridHeight;

        // Draw snake
        paint.Color = Properties.SnakeColor.CurrentValue;
        foreach (var segment in _snake)
        {
            var rect = new SKRect(
                segment.X * cellW,
                segment.Y * cellH,
                (segment.X + 1) * cellW,
                (segment.Y + 1) * cellH
            );

            canvas.DrawRect(rect, paint);
        }

        // Draw food
        if (Properties.SpawnFood.CurrentValue)
        {
            paint.Color = Properties.FoodColor.CurrentValue;
            var foodRec = new SKRect(
                 _food.X * cellW,
                 _food.Y * cellH,
                 (_food.X + 1) * cellW,
                 (_food.Y + 1) * cellH
            );

            canvas.DrawRect(foodRec, paint);
        }
    }

    public void Restart()
    {
        int gridWidth = Properties.GridWidth.CurrentValue;
        int gridHeight = Properties.GridHeight.CurrentValue;

        _tickTimer = 0;

        _snake.Clear();

        SKPointI start = new(gridWidth / 2, gridHeight / 2);
        _snake.Add(start);

        if (Properties.SpawnFood.CurrentValue)
            SpawnFood();
    }

    private bool IsPointEmpty(SKPointI point)
    {
        return !_snake.Contains(point);
    }

    private SKPointI GetDirection(int index)
    {
        SKPointI dir = _directions[index % 4];
        return dir;
    }

    private SKPointI GetRandomEmptyDirection(SKPointI point)
    {
        int gridWidth = Properties.GridWidth.CurrentValue;
        int gridHeight = Properties.GridHeight.CurrentValue;
        int rngIndex = _rng.Next(4);

        for (int i = 0; i < 4; i++)
        {
            SKPointI rndDir = GetDirection(rngIndex + i);

            SKPointI newHead = new(
                (point.X + rndDir.X + gridWidth) % gridWidth,
                (point.Y + rndDir.Y + gridHeight) % gridHeight
            );

            if (IsPointEmpty(newHead))
                return rndDir;
        }

        return SKPointI.Empty;
    }

    private void SpawnFood()
    {
        int gridWidth = Properties.GridWidth.CurrentValue;
        int gridHeight = Properties.GridHeight.CurrentValue;
        int rngX = _rng.Next(gridWidth);
        int rngY = _rng.Next(gridHeight);

        for (int y = 0; y < gridHeight; y++)
        {
            for (int x = 0; x < gridWidth; x++)
            {
                SKPointI point = new((rngX + x) % gridWidth, (rngY + y) % gridHeight);

                if (IsPointEmpty(point))
                {
                    _food = point;
                    return;
                }
            }
        }
    }

    private void UpdateSnake()
    {
        int gridWidth = Properties.GridWidth.CurrentValue;
        int gridHeight = Properties.GridHeight.CurrentValue;
        int MinLength = Properties.MinLength.CurrentValue;
        bool SpawnFood = Properties.SpawnFood.CurrentValue;

        SKPointI head = _snake[0];
        SKPointI newHead;

        if (Properties.SpawnFood.CurrentValue)
        {
            // Head to food
            if (head.Y != _food.Y)
            {
                if (head.Y > _food.Y)
                    _direction = GetDirection(2);
                else
                    _direction = GetDirection(0);
            }
            else
            {
                if (head.X > _food.X)
                    _direction = GetDirection(3);
                else
                    _direction = GetDirection(1);
            }
        }
        else if (_rng.NextSingle() <= 0.1)
        {
            // Head to a random direction
            _direction = GetRandomEmptyDirection(head);

            if (_direction.IsEmpty)
            {
                Restart();
                return;
            }
        }

        newHead = new SKPointI(
            (head.X + _direction.X + gridWidth) % gridWidth,
            (head.Y + _direction.Y + gridHeight) % gridHeight
        );

        if (!IsPointEmpty(newHead))
        {
            _direction = GetRandomEmptyDirection(head);

            if (_direction.IsEmpty)
            {
                Restart();
                return;
            }

            newHead = new SKPointI(
                (head.X + _direction.X + gridWidth) % gridWidth,
                (head.Y + _direction.Y + gridHeight) % gridHeight
            );
        }

        _snake.Insert(0, newHead);

        if (SpawnFood && newHead == _food)
        {
            this.SpawnFood();
        }
        else if (_snake.Count > MinLength)
        {
            _snake.RemoveAt(_snake.Count - 1);
        }
    }
}