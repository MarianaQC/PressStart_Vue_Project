<script setup lang="ts">
import { ref } from "vue";
import { AuthService } from "@/services/AuthService";
import { useRouter } from "vue-router";

const name = ref("");
const email = ref("");
const error = ref("");
const router = useRouter();

function handleRegister() {
  error.value = "";

  const success = AuthService.register(name.value, email.value);

  if (!success) {
    error.value = "El usuario ya existe";
    return;
  }

  router.push("/");
}
</script>

<template>
  <!-- FONDO -->
  <div class="register-bg full-center">
    <!-- CARD -->
    <div class="card-gamer" style="max-width: 420px; width: 100%;">
      <h2 class="text-center title-gamer mb-2">🕹️ NUEVO JUGADOR</h2>

      <p class="text-center text-muted mb-4">
        Crea tu cuenta para entrar a la biblioteca
      </p>

      <form @submit.prevent="handleRegister">
        <input
            v-model="name"
            class="form-control mb-3"
            placeholder="Usuario"
            required
        />

        <input
            v-model="email"
            type="email"
            class="form-control mb-3"
            placeholder="Email"
            required
        />

        <div v-if="error" class="alert alert-danger py-2">
          {{ error }}
        </div>

        <button class="btn btn-play w-100 mb-3">
          Registrarse
        </button>
      </form>

      <p class="text-center mt-4 mb-0">
        ¿Ya tienes cuenta?
        <router-link to="/">Inicia sesión</router-link>
      </p>
    </div>
  </div>
</template>

<style scoped>
/* Fondo PlayStation */
.register-bg {
  min-height: 100vh;
  background-image: linear-gradient(
      rgba(10, 10, 25, 0.85),
      rgba(10, 10, 25, 0.85)
  ),
  url("@/assets/home-bg.jpg");
  background-size: cover;
  background-position: center;
}

/* Centrado total */
.full-center {
  display: flex;
  justify-content: center;
  align-items: center;
}

/* Card gamer */
.card-gamer {
  background: #ffffff;
  border-radius: 14px;
  padding: 2rem;
  box-shadow: 0 20px 40px rgba(0, 0, 0, 0.35);
}

/* Título */
.title-gamer {
  font-weight: 800;
  letter-spacing: 1px;
}

/* Botón */
.btn-play {
  background-color: #1f3cff;
  color: white;
  font-weight: 600;
}

.btn-play:hover {
  background-color: #162dcc;
}
</style>
