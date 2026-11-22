using SnakeGame.Core;
using System;
using System.Collections.Generic;
using System.Text;

namespace SnakeGame.Tests
{
    public class KeyBoardControllerTests
    {

        [Fact]
        public void GetDirection_MoiTickLayMotHuongTheoThuTu()
        {
            var controller = new KeyboardController();
            controller.Enqueue(Direction.Up);
            controller.Enqueue(Direction.Left);

            Assert.Equal(Direction.Up, controller.GetDirection(null!, null!));
            Assert.Equal(Direction.Left, controller.GetDirection(null!, null!));
            Assert.Null(controller.GetDirection(null!, null!));
        }

        // Bỏ phím trùng
        [Fact]
        public void Enqueue_PhimTrungHuongCuoi_BiBoQua()
        {
            var controller = new KeyboardController();
            controller.Enqueue(Direction.Up);
            controller.Enqueue(Direction.Up);

            Assert.Equal(Direction.Up, controller.GetDirection(null!, null!));
            Assert.Null(controller.GetDirection(null!, null!));
        }

        // Giới hạn hàng đợi (3 hướng)
        [Fact]
        public void Enqueue_QuaBaPhim_BoQuaHuongMoi()
        {
            var controller = new KeyboardController();

            controller.Enqueue(Direction.Up);
            controller.Enqueue(Direction.Left);
            controller.Enqueue(Direction.Down);
            controller.Enqueue(Direction.Right);

            Assert.Equal(Direction.Up, controller.GetDirection(null!, null!));
            Assert.Equal(Direction.Left, controller.GetDirection(null!, null!));
            Assert.Equal(Direction.Down, controller.GetDirection(null!, null!));
            Assert.Null(controller.GetDirection(null!, null!));
        }

        // Mỗi rắn một hàng đợi riêng
        [Fact]
        public void HaiController_KhongDungChungHangDoi()
        {
            var arrows = new KeyboardController();
            var wasd = new KeyboardController();

            arrows.Enqueue(Direction.Up);
            wasd.Enqueue(Direction.Left);

            Assert.Equal(Direction.Up, arrows.GetDirection(null!, null!));
            Assert.Null(arrows.GetDirection(null!, null!));

            Assert.Equal(Direction.Left, wasd.GetDirection(null!, null!));
            Assert.Null(wasd.GetDirection(null!, null!));
        }


    }
}
