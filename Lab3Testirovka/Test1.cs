namespace Lab3Testirovka
{
    [TestClass]
    public class PasswordTests
    {
        [TestMethod]
        ///<summary>
        ///Позитивный тест
        ///Пароль должен быть правильным
        ///</summary>
        public void RightPassword()
        {
            Password p = new Password("abc123");
            Assert.IsTrue(p.IsValid());
        }
        ///<summary>
        ///Негативный тест
        ///Пароль неверный слишком короткий
        ///</summary>
        [TestMethod]
        public void ShortPassword()
        {
            Password p = new Password("a1b2");
            Assert.IsFalse(p.IsValid());
        }
        ///<summary>
        ///Негативный тест
        ///Пароль неверный слишком длинный
        ///</summary>
        [TestMethod]
        public void TooLongPassword()
        {
            Password p = new Password("abcdefghijk1");
            Assert.IsFalse(p.IsValid());
        }
        ///<summary>
        ///Негативный тест
        ///Пароль неверный не имеет достаточно цифр
        ///</summary>
        [TestMethod]
        public void WithEnoughDigitsPassword()
        {
            Password p = new Password("abcdefg1");
            Assert.IsFalse(p.IsValid());
        }
    }
}