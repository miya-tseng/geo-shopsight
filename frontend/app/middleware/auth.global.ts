export default defineNuxtRouteMiddleware(async (to) => {
  const session = useSessionStore()
  if (!session.loaded) {
    await session.load()
  }
  if (!session.signedIn && to.path !== '/') {
    return navigateTo('/')
  }
})
