// The measure of the audience (docs/architecture.md, D9, complement of 2027-01-01): the visits are counted by SideHub, a tool of the
// same publisher, without any cookie. Its script is the only resource of another origin that a page loads: the content security
// policy of the server (web/deploy/Caddyfile) names its origin, and the tests and the verification of a deployment accept this
// address and no other. The script cleans the address of a page in the browser before it sends it: nothing after « ? », so never the
// household of the simulator. It sends from the domains of the site alone: nothing from a test or a rehearsal.
export const audienceOrigin = "https://stats.sidehub.io";

export const audienceScript = `${audienceOrigin}/83p34mrdvk.js`;
