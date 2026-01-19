<script setup lang="ts">
import { ref, onMounted } from "vue";
import { useRouter } from "vue-router";
import { AuthService } from "@/services/AuthService";

const router = useRouter();

const title = ref("");
const file = ref<File | null>(null);
const games = ref<any[]>([]);

/* 🔐 Logout */
function logout() {
  AuthService.logout();
  router.push("/login");
}

/* 📂 Seleccionar archivo */
function handleFile(e: Event) {
  const target = e.target as HTMLInputElement;
  if (target.files && target.files.length > 0) {
    file.value = target.files[0];
  }
}

/* ☁️ Subir a Cloudinary */
async function uploadGame() {
  if (!title.value || !file.value) {
    alert("Debes ingresar un título y una imagen");
    return;
  }

  const formData = new FormData();
  formData.append("file", file.value);
  formData.append("upload_preset", "press_start");

  const res = await fetch(
      "https://api.cloudinary.com/v1_1/dvbm5agst/image/upload",
      {
        method: "POST",
        body: formData,
      }
  );

  const data = await res.json();

  const newGame = {
    title: title.value,
    url: data.secure_url,
    date: new Date().toLocaleDateString(),
  };

  games.value.unshift(newGame);

  localStorage.setItem("games_gallery", JSON.stringify(games.value));

  title.value = "";
  file.value = null;
}

/* 🔄 Cargar galería */
onMounted(() => {
  const saved = localStorage.getItem("games_gallery");
  if (saved) {
    games.value = JSON.parse(saved);
  }
});
</script>

<template>
  <div class="admin-bg min-vh-100">
    <!-- NAVBAR -->
    <nav class="navbar navbar-dark bg-dark px-4">
      <strong>🎮 PRESS START · Admin Panel</strong>
      <button class="btn btn-outline-light btn-sm" @click="logout">
        Cerrar sesión
      </button>
    </nav>

    <!-- CONTENIDO -->
    <div class="container py-5">
      <!-- FORMULARIO -->
      <div class="row justify-content-center mb-5">
        <div class="col-md-6">
          <div class="card shadow-lg border-0 p-4">
            <h5 class="text-center mb-3">Agregar videojuego</h5>

            <input
                v-model="title"
                class="form-control mb-3"
                placeholder="Título del videojuego"
            />

            <input
                type="file"
                class="form-control mb-4"
                accept="image/*"
                @change="handleFile"
            />

            <button class="btn btn-primary w-100" @click="uploadGame">
              Subir a galería
            </button>
          </div>
        </div>
      </div>

      <!-- GALERÍA -->
      <h4 class="text-center text-light mb-4">
        Biblioteca de videojuegos
      </h4>

      <div class="row g-4 justify-content-center">
        <div
            v-for="g in games"
            :key="g.title"
            class="col-sm-6 col-md-4 col-lg-3"
        >
          <div class="card game-card h-100">
            <img :src="g.url" class="img-fluid rounded-top" />
            <div class="card-body text-center">
              <h6 class="fw-semibold mb-1">{{ g.title }}</h6>
              <small class="text-muted">{{ g.date }}</small>
            </div>
          </div>
        </div>
      </div>

      <div v-if="!games.length" class="text-center text-light mt-5">
        Aún no hay videojuegos en la galería 🎮
      </div>
    </div>
  </div>
</template>

<style scoped>
.admin-bg {
  min-height: 100vh;
  background-image: linear-gradient(
      rgba(10, 10, 25, 0.85),
      rgba(10, 10, 25, 0.85)
  ),
  url("@/assets/ps-bg.jpg");
  background-size: cover;
  background-position: center;
}


.game-card {
  border: none;
  border-radius: 12px;
  overflow: hidden;
  transition: transform 0.2s ease;
}

.game-card:hover {
  transform: translateY(-4px);
}
</style>
