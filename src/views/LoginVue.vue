<script setup lang="ts">
import { ref } from "vue";
import { AuthService } from "@/services/AuthService";
import { useRouter } from "vue-router";

const name = ref("");
const email = ref("");
const error = ref("");
const router = useRouter();

function handleLogin() {
  error.value = "";

  const user = AuthService.login(name.value, email.value);

  if (!user) {
    error.value = "Credenciales incorrectas";
    return;
  }

  router.push(user.role === "Admin" ? "/admin" : "/user");
}

function fillAdmin() {
  name.value = "admin";
  email.value = "admin@riwi.io";
}

function fillUser() {
  name.value = "user";
  email.value = "user@riwi.io";
}
</script>

<template>
  <div class="auth-bg full-center">
    <div class="card-gamer" style="max-width: 420px; width: 100%;">
      <h2 class="text-center title-gamer mb-2">🎮 PRESS START</h2>
      <p class="text-center text-muted mb-4">
        Inicia sesión para entrar a la biblioteca
      </p>

      <form @submit.prevent="handleLogin">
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
          Iniciar sesión
        </button>

        <div class="d-flex gap-2">
          <button
              type="button"
              class="btn btn-outline-primary w-100"
              @click="fillAdmin"
          >
            Admin
          </button>

          <button
              type="button"
              class="btn btn-outline-secondary w-100"
              @click="fillUser"
          >
            Usuario
          </button>
        </div>
      </form>

      <p class="text-center mt-4 mb-0">
        ¿No tienes cuenta?
        <router-link to="/register">Regístrate</router-link>
      </p>
    </div>
  </div>
</template>

<style scoped>
.auth-bg {
  min-height: 100vh;
  background-image: linear-gradient(
      rgba(10, 10, 25, 0.85),
      rgba(10, 10, 25, 0.85)
  ),
  url("@/assets/home-bg.jpg");
  background-size: cover;
  background-position: center;
}
</style>
