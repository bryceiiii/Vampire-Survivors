using NUnit.Framework;
using UnityEngine;

/// <summary>
/// Feature 2: 玩家移动（BDD 规格 bdd-features-v1.md）
/// 核心诉求：摇杆优先于键盘，lastMoveDirection 记录移动朝向供近战武器读取。
/// </summary>
public class Feature2_MovementTests : BddTestBase
{
    // Scenario: 摇杆激活时优先使用摇杆输入
    [Test]
    public void Update_WithActiveJoystick_UsesJoystickDirection()
    {
        // Given: 摇杆激活，输出方向 (0.7, 0.3)
        var player = CreatePlayerController();
        var joystick = CreateJoystick();
        SetJoystickActive(joystick, new Vector2(0.7f, 0.3f));

        // When: 玩家更新一帧
        InvokeUpdate(player);

        // Then: lastMoveDirection 记录摇杆方向
        Assert.AreEqual(new Vector3(0.7f, 0.3f, 0f), player.lastMoveDirection,
            "移动方向应来自摇杆");
    }

    // Scenario: 摇杆未激活时回退键盘；停止移动时 lastMoveDirection 保持最后方向
    [Test]
    public void Update_WithoutInput_KeepsLastMoveDirection()
    {
        // Given: 摇杆未激活，键盘无输入（Input.GetAxisRaw 在测试中返回 0）
        var player = CreatePlayerController();
        CreateJoystick(); // 仅注册单例，未激活
        player.lastMoveDirection = new Vector3(1f, 0f, 0f);

        // When: 玩家更新一帧（无任何输入）
        InvokeUpdate(player);

        // Then: lastMoveDirection 保持上一帧方向不变
        Assert.AreEqual(new Vector3(1f, 0f, 0f), player.lastMoveDirection,
            "停止移动时应保留最后移动方向");
    }

    // Scenario: 摇杆未激活时 GetMoveInput 返回零
    [Test]
    public void GetMoveInput_ReturnsZero_WhenInactive()
    {
        // Given: 摇杆未激活
        CreateJoystick();

        // When/Then: 返回零向量（回退到键盘）
        Assert.AreEqual(Vector2.zero, VirtualJoystick.GetMoveInput());
    }

    // Scenario: 摇杆激活时 GetMoveInput 返回方向
    [Test]
    public void GetMoveInput_ReturnsDirection_WhenActive()
    {
        // Given: 摇杆激活，方向 (0.5, 0.5)
        var joystick = CreateJoystick();
        SetJoystickActive(joystick, new Vector2(0.5f, 0.5f));

        // When/Then: 返回注入的方向
        Assert.AreEqual(new Vector2(0.5f, 0.5f), VirtualJoystick.GetMoveInput());
    }
}
