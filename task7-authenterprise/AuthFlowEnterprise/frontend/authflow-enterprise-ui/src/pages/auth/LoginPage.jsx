import { useState } from "react";

import { useForm } from "react-hook-form";

import { useNavigate } from "react-router-dom";

import { loginUser }
from "../../services/authService";

function LoginPage() {

  const {
    register,
    handleSubmit
  } = useForm();

  const navigate = useNavigate();

  const [errorMessage, setErrorMessage]
    = useState("");

  const [loading, setLoading]
    = useState(false);

  const onSubmit = async (data) => {

    try {

      setLoading(true);

      setErrorMessage("");

      const response =
        await loginUser(data);

      localStorage.setItem(
        "token",
        response.accessToken
      );

      localStorage.setItem(
        "refreshToken",
        response.refreshToken
      );

      localStorage.setItem(
        "role",
        response.role
      );

      if (response.isFirstLogin) {

        navigate("/change-password");

        return;
      }

      if (response.role === "Admin") {

        navigate("/admin");

      } else {

        navigate("/home");
      }

    } catch (error) {

      setErrorMessage(
        error.response?.data?.message
        || "Login failed"
      );

    } finally {

      setLoading(false);
    }
  };

  return (
    <div
      className="
      min-h-screen
      flex
      items-center
      justify-center
      bg-gradient-to-br
      from-blue-100
      to-blue-300
    "
    >
      <div
        className="
        bg-white
        p-10
        rounded-3xl
        shadow-2xl
        w-full
        max-w-md
      "
      >

        <h1
          className="
          text-4xl
          font-bold
          text-center
          text-blue-700
          mb-2
        "
        >
          AuthFlow
        </h1>

        <p
          className="
          text-center
          text-gray-500
          mb-8
        "
        >
          Enterprise Authentication
        </p>

        {
          errorMessage && (

            <div
              className="
              bg-red-100
              text-red-700
              px-4
              py-3
              rounded-lg
              mb-5
            "
            >
              {errorMessage}
            </div>
          )
        }

        <form
          onSubmit={handleSubmit(onSubmit)}
        >

          <div className="mb-5">

            <label
              className="
              block
              mb-2
              font-medium
            "
            >
              Email
            </label>

            <input
              type="email"

              {...register("email")}

              className="
              w-full
              border
              rounded-xl
              px-4
              py-3
              focus:outline-none
              focus:ring-2
              focus:ring-blue-500
            "

              placeholder="Enter email"
            />
          </div>

          <div className="mb-6">

            <label
              className="
              block
              mb-2
              font-medium
            "
            >
              Password
            </label>

            <input
              type="password"

              {...register("password")}

              className="
              w-full
              border
              rounded-xl
              px-4
              py-3
              focus:outline-none
              focus:ring-2
              focus:ring-blue-500
            "

              placeholder="Enter password"
            />
          </div>

          <button
            type="submit"

            disabled={loading}

            className="
            w-full
            bg-blue-600
            hover:bg-blue-700
            text-white
            py-3
            rounded-xl
            font-semibold
            transition
          "
          >
            {
              loading
                ? "Logging in..."
                : "Login"
            }
          </button>

        </form>

      </div>
    </div>
  );
}

export default LoginPage;