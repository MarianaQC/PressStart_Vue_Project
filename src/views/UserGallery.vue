<script setup lang="ts">
import { ref, onMounted } from "vue";
import { useRouter } from "vue-router";
import { AuthService } from "@/services/AuthService";

const router = useRouter();
const games = ref<any[]>([]);

/* 🔐 Logout */
function logout() {
  AuthService.logout();
  router.push("/login");
}

/* 📥 Cargar galería subida por admin */
onMounted(() => {
  const saved = localStorage.getItem("games_gallery");
  if (saved) {
    games.value = JSON.parse(saved);
  }
});
</script>

<template>
  <div class="user-bg">
    <!-- NAVBAR -->
    <nav class="navbar navbar-dark bg-dark px-4">
      <strong>🎮 PRESS START · Biblioteca</strong>
      <button class="btn btn-outline-light btn-sm" @click="logout">
        Cerrar sesión
      </button>
    </nav>

    <!-- CONTENIDO -->
    <div class="container py-5">
      <h3 class="text-center text-light mb-4">
        Biblioteca de videojuegos
      </h3>

      <div
          v-if="games.length"
          class="row g-4 justify-content-center"
      >
        <div
            v-for="g in games"
            :key="g.title"
            class="col-sm-6 col-md-4 col-lg-3"
        >
          <div class="card game-card h-100">
            <img :src="g.url" class="img-fluid" />
            <div class="card-body text-center">
              <h6 class="fw-semibold mb-1">{{ g.title }}</h6>
              <small class="text-muted">{{ g.date }}</small>
            </div>
          </div>
        </div>
      </div>

      <!-- MENSAJE SI NO HAY JUEGOS -->
      <div
          v-else
          class="text-center text-light mt-5"
      >
        <h5>Aún no hay videojuegos disponibles 🎮</h5>
        <p class="text-muted">
          El administrador aún no ha subido contenido.
        </p>
      </div>
    </div>
  </div>
</template>

<style scoped>
.user-bg {
  min-height: 100vh;
  background-image: linear-gradient(
      rgba(10, 10, 25, 0.85),
      rgba(10, 10, 25, 0.85)
  ),
  url("@/assets/user-bg.jpg");
  background-size: cover;
  background-position: center;
  background-attachment: fixed;
}

/* Cards */
.game-card {
  border: none;
  border-radius: 14px;
  overflow: hidden;
  background: rgba(255, 255, 255, 0.95);
  transition: transform 0.25s ease, box-shadow 0.25s ease;
}

.game-card img {
  height: 200px;
  object-fit: cover;
}

.game-card:hover {
  transform: translateY(-6px) scale(1.02);
  box-shadow: 0 18px 40px rgba(0, 0, 0, 0.45);
}
</style>
