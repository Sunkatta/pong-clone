using Godot;
using Pong.Domain;
using Pong.Application.Interfaces.UseCases;
using Pong.Application.UseCases;
using Pong.Persistence;
using Pong.Infrastructure;
using System;

public partial class Main : Node2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GD.Print("Godot is running!");

		GD.Print("Domain namespace imported.");
		GD.Print("Application namespace imported.");
		GD.Print("Persistence namespace imported.");
		GD.Print("Infrastructure namespace imported.");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
