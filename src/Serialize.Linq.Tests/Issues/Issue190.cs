using Microsoft.VisualStudio.TestTools.UnitTesting;
using Serialize.Linq.Serializers;
using System;
using System.Linq.Expressions;

namespace Serialize.Linq.Tests.Issues
{
    /// <summary>
    /// https://github.com/esskar/Serialize.Linq/issues/190
    /// </summary>
    [TestClass]
    public class Issue190
    {
        [TestMethod]
        public void Issue190_ParameterFieldMistakenForParameterItself()
        {
            var FieldParameterMistakenIdentity = new TestClass();

            if (nameof(FieldParameterMistakenIdentity) != nameof(TestClass.FieldParameterMistakenIdentity))
            {
                throw new Exception("Issue 190: Error in test code. Variable containing test object must be named same as a field within it for test to detect Issue 190.");
            }

            var serializer = new ExpressionSerializer(new XmlSerializer());

            Expression<Func<TestClass>> originalExpression = () => FieldParameterMistakenIdentity;

            var serializedData = serializer.SerializeText(originalExpression);

            try
            {
                var deserializedExpression = serializer.DeserializeText(serializedData);
            }
            catch (ArgumentException ex)
            {
                if (ex.ToString().Contains(nameof(TestClass.IfYouSeeThisTheresAnError)))
                {
                    throw new Exception("Issue 190. Object field got mistaken for object parameter due to matching naming!", ex);
                }

                // unrelated error
                throw;
            }
        }

        private sealed class TestClass
        {
            public IfYouSeeThisTheresAnError FieldParameterMistakenIdentity;

            internal sealed class IfYouSeeThisTheresAnError { }
        }
    }
}
